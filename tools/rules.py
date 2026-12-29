"""Runs the tests of the game's rules (game/Assets/Lantern/Rules) without starting Unity.

  python tools/rules.py                all of them
  python tools/rules.py WorldTests     only those whose full name contains this
  python tools/rules.py --together     all of them, in four parts at the same time, and which took longest. For
                                       GitHub's machines: on the PC it would take four times the memory

It uses the .NET kit that comes with Unity, or any `dotnet` 10 on the PATH. The first run downloads the test
packages from nuget.org; later runs need no internet. Runs take turns and rest in between (see turns.py). Exit code 0: every test passed, and there was at least one.
"""
import collections
import os
import pathlib
import re
import shutil
import subprocess
import sys
import tempfile
import threading
import xml.etree.ElementTree

import turns

ROOT = pathlib.Path(__file__).resolve().parent.parent
TESTS = ROOT / "tools/rules/tests/RulesTests.csproj"
SPACE = "{http://microsoft.com/schemas/VisualStudio/TeamTest/2010}"
PARTS = 4  # as many as GitHub's machines have cores
MOST_MEMORY = 12 * 1024 ** 3  # in bytes, for all parts. GitHub's machines have 16 GB, and the tests need about 3.
# The slowest classes, slowest first, so that no two of the slowest share a part.
SLOW = ["CityChambersTests", "CityFindsTests", "MeadowBurrowsTests", "LargerWorldTests", "ChambersOfKindsTests", "CityChecksTests",
        "GreatPlacesTests", "MeadowPlacesTests", "WorldMessagesTests", "MadeWorldTests", "CraftingRandomTests", "PegRouteTests",
        "SmallPlanSavedTests"]
# Tests with a narrow limit of time. Beside others they fail by chance, and then every planted mistake looks noticed. So
# they run after the parts, alone.
ALONE = ["LowNoteTests.AStrikeAndItsListeningTakeLessThan1Ms"]
# Printed when it is this run's turn and all is built. break_rules.py waits for it.
BEGIN = "The tests begin."
# No tests found would otherwise count as a pass.
AT_LEAST_ONE = ["--", "RunConfiguration.TreatNoTestsAsError=true"]


def dotnet():
    version = re.search(r"m_EditorVersion: (\S+)", (ROOT / "game/ProjectSettings/ProjectVersion.txt").read_text())[1]
    with_unity = pathlib.Path(f"C:/Program Files/Unity/Hub/Editor/{version}/Editor/Data/DotNetSdk/dotnet.exe")
    found = str(with_unity) if with_unity.exists() else shutil.which("dotnet")
    return found or sys.exit(f"No .NET kit: neither {with_unity} nor a dotnet on the PATH.")


def part_filter(part, parts, names):
    """Which tests are in a part. Each part leaves out what is in those before it, and the last takes all the rest:
    so every test is in exactly one, also one whose class is not in `names`. Only those of ALONE are in none."""
    mine = [f"FullyQualifiedName~.{name}." for name in names[part - 1::parts]]
    before = [f"FullyQualifiedName!~.{name}" for name in ALONE]
    before += [f"FullyQualifiedName!~.{name}." for one in range(1, part) for name in names[one - 1::parts]]
    return "&".join(before + ([f"({'|'.join(mine)})"] if part < parts else []))


def classes():
    """The names of the test classes, in the order in which they are dealt out to the parts."""
    names = sorted(file.stem for file in (ROOT / "game/Assets/Lantern/Tests/Rules").rglob("*Tests.cs"))
    return sorted(names, key=lambda name: SLOW.index(name) if name in SLOW else len(SLOW))


def slowest(results, many=8):
    """The slowest tests and classes in files of results, as lines to print."""
    tests, whole = [], collections.Counter()
    for part, file in enumerate(results, 1):
        found = xml.etree.ElementTree.parse(file).getroot()
        of = {one.get("id"): method.get("className").split(",")[0].rsplit(".", 1)[-1]
              for one in found.iter(SPACE + "UnitTest") for method in one.iter(SPACE + "TestMethod")}
        import datetime
        at = lambda text: datetime.datetime.fromisoformat(text[:26].rstrip("Z")).timestamp()
        rows = sorted((at(one.get("startTime")), at(one.get("endTime")), one.get("duration"), of[one.get("testId")] + "." + one.get("testName")[:80]) for one in found.iter(SPACE + "UnitTestResult"))
        print("PART", part, "from", rows[0][0], "to", rows[-1][1], "whole", round(rows[-1][1] - rows[0][0]), len(rows))
        took_by = collections.Counter()
        for a, b in zip(rows, rows[1:]):
            took_by[a[3].split(".")[0]] += b[0] - a[0]
        print("GAPS", part, [(name, round(took)) for name, took in took_by.most_common(25)])
        for size, a, b in sorted(((b[0] - a[0], a, b) for a, b in zip(rows, rows[1:])), reverse=True)[:12]:
            print("GAP", part, round(size, 1), a[2], a[3], "->", b[3])
        for one in found.iter(SPACE + "UnitTestResult"):
            hours, minutes, seconds = one.get("duration", "0:0:0").split(":")
            took = int(hours) * 3600 + int(minutes) * 60 + float(seconds)
            tests.append((took, f"{of[one.get('testId')]}.{one.get('testName')}"))
            whole[f"{of[one.get('testId')]} (part {part})"] += took
    return [f"{took:6.1f} s  {name}" for took, name in sorted(tests, reverse=True)[:many]
            + [(took, "all of " + name) for name, took in whole.most_common(2 * many)]]


def together(command, settings):
    """Runs the parts side by side. What they print comes line by line, as it happens."""
    # A planted mistake may make a loop that takes memory for ever. Then its test fails, and not the whole machine.
    settings = {**settings, "DOTNET_GCHeapHardLimit": hex(MOST_MEMORY // PARTS)}
    results = pathlib.Path(tempfile.mkdtemp())
    runs = [subprocess.Popen(command + ["--logger", f"trx;LogFileName={results / f'{part}.trx'}",
                                        "--filter", part_filter(part, PARTS, classes()), *AT_LEAST_ONE],
                             env=settings, stdout=subprocess.PIPE, stderr=subprocess.STDOUT)
            for part in range(1, PARTS + 1)]

    def pass_on(run):
        for line in run.stdout:
            sys.stdout.buffer.write(line)
            sys.stdout.buffer.flush()
    readers = [threading.Thread(target=pass_on, args=(run,)) for run in runs]
    for reader in readers:
        reader.start()
    for reader in readers:
        reader.join()
    codes = [run.wait() for run in runs]
    alone = "|".join(f"FullyQualifiedName~.{name}" for name in ALONE)
    codes.append(subprocess.run(command + ["--filter", alone, *AT_LEAST_ONE], env=settings).returncode)
    if len(files := sorted(results.glob("*.trx"))) == PARTS:
        print("The slowest:", *slowest(files), sep="\n", flush=True)
    # A part that was killed has a code below 0.
    return next((code for code in codes if code), 0)


def main():
    if len(sys.argv) > 2 or sys.argv[1:2] in (["-h"], ["--help"]):
        sys.exit(__doc__)
    command = [dotnet(), "test", str(TESTS), "--nologo", "--verbosity", "quiet", "--no-build",
               "--logger", "console;verbosity=minimal"]
    settings = {**os.environ, "DOTNET_CLI_TELEMETRY_OPTOUT": "1", "DOTNET_NOLOGO": "1", "DOTNET_CLI_UI_LANGUAGE": "en",
                # Otherwise helper programs stay in memory after the run, on a PC with 8 GB.
                "MSBUILDDISABLENODEREUSE": "1", "UseSharedCompilation": "false"}
    with turns.mine("tests of the rules " + "".join(sys.argv[1:2])):
        code = subprocess.run([dotnet(), "build", str(TESTS), "--nologo", "--verbosity", "quiet"], env=settings).returncode
        if code:
            sys.exit(code)
        print(BEGIN, flush=True)
        if sys.argv[1:] == ["--together"]:
            code = together(command, settings)
        else:
            only = ["--filter", f"FullyQualifiedName~{sys.argv[1]}"] if len(sys.argv) == 2 else []
            code = subprocess.run(command + only + AT_LEAST_ONE, env=settings).returncode
    sys.exit(code)


if __name__ == "__main__":
    main()
