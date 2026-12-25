"""Runs the tests of the game's rules (game/Assets/Lantern/Rules) without starting Unity.

  python tools/rules.py                all of them
  python tools/rules.py WorldTests     only those whose full name contains this
  python tools/rules.py --three        all of them, in three parts at the same time, and the slowest of each. For
                                       GitHub's machines: on the PC it would take three times the memory

It uses the .NET kit that comes with Unity, or any `dotnet` 10 on the PATH. The first run downloads the test
packages from nuget.org; later runs need no internet. Runs take turns and rest in between (see turns.py). Exit code 0: every test passed, and there was at least one.
"""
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
# No tests found would otherwise count as a pass.
AT_LEAST_ONE = ["--", "RunConfiguration.TreatNoTestsAsError=true"]


def dotnet():
    version = re.search(r"m_EditorVersion: (\S+)", (ROOT / "game/ProjectSettings/ProjectVersion.txt").read_text())[1]
    with_unity = pathlib.Path(f"C:/Program Files/Unity/Hub/Editor/{version}/Editor/Data/DotNetSdk/dotnet.exe")
    found = str(with_unity) if with_unity.exists() else shutil.which("dotnet")
    return found or sys.exit(f"No .NET kit: neither {with_unity} nor a dotnet on the PATH.")


def part_filter(part, parts, names):
    """Which tests are in a part. Each part leaves out what is in those before it, and the last takes all the rest:
    so every test is in exactly one, also one whose class is not in `names`."""
    mine = [f"FullyQualifiedName~.{name}." for name in names[part - 1::parts]]
    before = [f"FullyQualifiedName!~.{name}." for one in range(1, part) for name in names[one - 1::parts]]
    return "&".join(before + ([f"({'|'.join(mine)})"] if part < parts else []))


def classes():
    """The names of the test classes. Those that look at many Worlds are slow and in one folder: they come first, to be spread evenly."""
    files = sorted((ROOT / "game/Assets/Lantern/Tests/Rules").rglob("*Tests.cs"), key=lambda file: (file.parent.name != "Making", file.stem))
    return [file.stem for file in files]


def slowest(results, many=12):
    """The slowest tests in a file of results, as lines to print."""
    tests = [(one.get("duration", "00:00:00"), one.get("testName")) for one in xml.etree.ElementTree.parse(results).iter()
             if one.tag.endswith("}UnitTestResult")]
    return [f"{duration[3:11]}  {name}" for duration, name in sorted(tests, reverse=True)[:many]]


def three(command, settings):
    """Builds once and then runs the three parts side by side. What they print comes line by line, as it happens."""
    code = subprocess.run([dotnet(), "build", str(TESTS), "--nologo", "--verbosity", "quiet"], env=settings).returncode
    if code:
        return code
    results = pathlib.Path(tempfile.mkdtemp())
    runs = [subprocess.Popen(command + ["--no-build", "--logger", f"trx;LogFileName={results / f'{part}.trx'}",
                                        "--filter", part_filter(part, 3, classes()), *AT_LEAST_ONE],
                             env=settings, stdout=subprocess.PIPE, stderr=subprocess.STDOUT)
            for part in (1, 2, 3)]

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
    for file in sorted(results.glob("*.trx")):
        print(f"The slowest of part {file.stem} (minutes:seconds):", *slowest(file), sep="\n", flush=True)
    # A part that was killed has a code below 0.
    return next((code for code in codes if code), 0)


def main():
    if len(sys.argv) > 2 or sys.argv[1:2] in (["-h"], ["--help"]):
        sys.exit(__doc__)
    command = [dotnet(), "test", str(TESTS), "--nologo", "--verbosity", "quiet",
               "--logger", "console;verbosity=minimal"]
    settings = {**os.environ, "DOTNET_CLI_TELEMETRY_OPTOUT": "1", "DOTNET_NOLOGO": "1", "DOTNET_CLI_UI_LANGUAGE": "en",
                # Otherwise helper programs stay in memory after the run, on a PC with 8 GB.
                "MSBUILDDISABLENODEREUSE": "1", "UseSharedCompilation": "false"}
    with turns.mine("tests of the rules " + "".join(sys.argv[1:2])):
        if sys.argv[1:] == ["--three"]:
            code = three(command, settings)
        else:
            only = ["--filter", f"FullyQualifiedName~{sys.argv[1]}"] if len(sys.argv) == 2 else []
            code = subprocess.run(command + only + AT_LEAST_ONE, env=settings).returncode
    sys.exit(code)


if __name__ == "__main__":
    main()
