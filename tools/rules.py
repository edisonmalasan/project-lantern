"""Runs the tests of the game's rules (game/Assets/Lantern/Rules) without starting Unity.

  python tools/rules.py                all of them
  python tools/rules.py WorldTests     only those whose full name contains this

It uses the .NET kit that comes with Unity, or any `dotnet` 10 on the PATH. The first run downloads the test
packages from nuget.org; later runs need no internet. Runs take turns and rest in between (see turns.py). Exit code 0: every test passed, and there was at least one.
"""
import os
import pathlib
import re
import shutil
import subprocess
import sys

import turns

ROOT = pathlib.Path(__file__).resolve().parent.parent
TESTS = ROOT / "tools/rules/tests/RulesTests.csproj"


def dotnet():
    version = re.search(r"m_EditorVersion: (\S+)", (ROOT / "game/ProjectSettings/ProjectVersion.txt").read_text())[1]
    with_unity = pathlib.Path(f"C:/Program Files/Unity/Hub/Editor/{version}/Editor/Data/DotNetSdk/dotnet.exe")
    found = str(with_unity) if with_unity.exists() else shutil.which("dotnet")
    return found or sys.exit(f"No .NET kit: neither {with_unity} nor a dotnet on the PATH.")


def main():
    if len(sys.argv) > 2 or sys.argv[1:2] in (["-h"], ["--help"]):
        sys.exit(__doc__)
    command = [dotnet(), "test", str(TESTS), "--nologo", "--verbosity", "quiet",
               "--logger", "console;verbosity=minimal"]
    if len(sys.argv) == 2:
        command += ["--filter", f"FullyQualifiedName~{sys.argv[1]}"]
    # No tests found would otherwise count as a pass.
    command += ["--", "RunConfiguration.TreatNoTestsAsError=true"]
    settings = {"DOTNET_CLI_TELEMETRY_OPTOUT": "1", "DOTNET_NOLOGO": "1", "DOTNET_CLI_UI_LANGUAGE": "en",
                # Otherwise helper programs stay in memory after the run, on a PC with 8 GB.
                "MSBUILDDISABLENODEREUSE": "1", "UseSharedCompilation": "false"}
    with turns.mine("tests of the rules " + "".join(sys.argv[1:2])):
        code = subprocess.run(command, env={**os.environ, **settings}).returncode
    sys.exit(code)


if __name__ == "__main__":
    main()
