"""Makes a Windows build ready to hand to a friend: one zip in game/Builds.

  python tools/build.py          the build to give to friends
  python tools/build.py --dev    a development build, for trying things on your own PC

Close the Unity Editor first. The zip stays on this PC: nothing is uploaded.
"""
import argparse
import datetime
import pathlib
import re
import shutil
import subprocess
import sys
import time
import zipfile

ROOT = pathlib.Path(__file__).resolve().parent.parent
GAME = ROOT / "game"
BUILDS = GAME / "Builds"
NAME = "Project Lantern"

# Valve's files. We may not hand them out until the developer has joined Steamworks and accepted
# Valve's agreement (docs/third-party.md). The game runs without them, but cannot use Steam.
STEAM_FILES = {"steam_api.dll", "steam_api64.dll", "steam_appid.txt"}

# The licences of the outside code inside the build, listed in docs/third-party.md.
NOTICES = {
    "FishNet": "Library/PackageCache/com.firstgeargames.fishnet@*/LICENSE.txt",
    "Parts inside FishNet": "Library/PackageCache/com.firstgeargames.fishnet@*/THIRD PARTY NOTICE.md",
    "Steamworks.NET": "Library/PackageCache/com.rlabrecque.steamworks.net@*/LICENSE.md",
    "FishNet code analysis": "Library/PackageCache/com.firstgeargames.fishnet@*/Runtime/Plugins/CodeAnalysis/LICENSE.txt",
    "FishNet demo code": "Library/PackageCache/com.firstgeargames.fishnet@*/Demos/Benchmarks/License.txt",
    "FishySteamworks": "Assets/ThirdParty/FishySteamworks/LICENSE.txt",
    "Newtonsoft.Json (comes with FishNet)": "Library/PackageCache/com.unity.nuget.newtonsoft-json@*/Third Party Notices.md",
}

# What the friends read. This is the only copy of the controls: change them here when a binding changes.
PLAY_ME = """PROJECT LANTERN - early test with plain shapes
Build of {date}, version {commit}. Please do not pass it on.

START
1. Right-click the zip and choose "Extract All". Do not start the game from inside the zip.
2. In the folder you extracted, open "Project Lantern" and double-click "Project Lantern.exe".

PLAY ALONE OR TOGETHER
Alone: press Play.
Together (2 players), with both PCs on the same home network (same router or Wi-Fi):
  Host:   press Play. To find your address, press the Windows key, type cmd, press Enter,
          type ipconfig and press Enter. Read the "IPv4 Address" line, for example 192.168.1.20
  Friend: type that address into "Host address" and press Join.
This copy cannot play over the internet. "Invite a friend" says a Steam file is missing:
that is expected, so you do not need another copy.

CONTROLS            KEYBOARD AND MOUSE        CONTROLLER (Xbox names in brackets)
Move                A and D, or arrow keys    Left stick or D-pad
Jump                Space                     South button (A)
Dash                Left Shift or K           Right shoulder, right trigger or east button (B)
Attack              Left mouse or J           West button (X)
Swing up or down    Hold up or down (W and S, or arrows, or stick) while you attack
Heal (hold)         F                         North button (Y)
Give Light          Hold Heal while your Tether holds them
Tether (hold)       Right mouse or L          Left trigger or left shoulder
Aim the Tether      Mouse                     Right stick
Tether on a friend  Hold to swing from them, tap to pull them. They break it with jump or dash.
As a fallen Ghost   Move to float, Attack to shove
Menu, to leave      Escape                    Start
Full screen/window  Alt + Enter
Close the game      Quit on the first screen, or Alt + F4

HOW IT WORKS
To begin the fight, jump and hit the piece hanging under the Bell.
A down swing works only in the air, and a hit with it bounces you up.
Your hits fill Light (the yellow bar). Healing spends it.
The Tether also attaches to the glowing hooks, to a Ghost and, once the piece under the Bell is
  broken, to the glowing point on the Bell while it is stuck: your friend's hits then count double.
To revive a fallen friend, stand next to the Ghost for a few seconds. It is faster while your
  Tether holds the Ghost, and a tap pulls it to you. Being hit starts the revive again.

IF WINDOWS WARNS YOU
"Windows protected your PC": this appears because the game is new and not signed.
  Only if you got the zip straight from the developer: click "More info", then "Run anyway".
A firewall question (usually on the Host, at the first Play): tick "Private networks" and press
  "Allow access". If you refuse, your friend cannot join.
  Windows can call a home network Public, and then ticking Private does not help: set the network
  to Private (Settings > Network & internet > your connection > Private network).
  To undo a refusal: press the Windows key, type "Allow an app through Windows Firewall", open it,
  click "Change settings" and tick "Private" beside every "Project Lantern" line.

IF SOMETHING BREAKS
"No game answered": check the address, that the Host is in the game and that both PCs are on the
  same network. Guest Wi-Fi often stops PCs from seeing each other.
Send the developer this file (paste the line into the address bar of File Explorer):
  %USERPROFILE%\\AppData\\LocalLow\\DefaultCompany\\Project Lantern\\Player.log
"""


def git(*args):
    return subprocess.run(["git", *args], cwd=ROOT, capture_output=True, text=True, check=True).stdout.strip()


def notices():
    """All licence texts in one file. A missing one stops the build: the zip may not go out without it."""
    parts = []
    for title, pattern in NOTICES.items():
        found = list(GAME.glob(pattern))
        if len(found) != 1:
            sys.exit(f"Expected one licence file at game/{pattern}, found {len(found)}. No zip was made.")
        parts.append(f"===== {title} =====\n\n{found[0].read_text(encoding='utf-8-sig').strip()}\n")
    return "\n\n".join(parts)


def project_settings():
    """The settings files. Unity rewrites some of them during a build."""
    return {path: path.read_bytes() for folder in ("Assets/Settings", "ProjectSettings")
            for path in (GAME / folder).rglob("*") if path.is_file()}


def put_back(before):
    """So that building never leaves changes to commit."""
    for path, content in project_settings().items():
        if path not in before:
            path.unlink()
        elif content != before[path]:
            path.write_bytes(before[path])


def remove_pc_paths(folder):
    """Compiled code can name the folder it was built in, and that path holds the Windows user name."""
    paths = re.compile(re.escape(str(ROOT).encode()) + rb"[^\0]*", re.IGNORECASE)
    for dll in folder.rglob("*.dll"):
        content = dll.read_bytes()
        # Keep only the file name, padded so that the file stays the same length.
        cleaned = paths.sub(lambda found: found[0].rsplit(b"\\", 1)[-1].ljust(len(found[0]), b"\0"), content)
        if cleaned != content:
            dll.write_bytes(cleaned)


def do_not_ship(path):
    """Unity names folders that are only for debugging like this."""
    return any("DoNotShip" in part or "DontShip" in part for part in path.parts)


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("--dev", action="store_true", help="a development build, not for friends")
    dev = parser.parse_args().dev

    started = time.monotonic()
    date = datetime.date.today().isoformat()
    commit = git("rev-parse", "--short", "HEAD")
    changed = git("status", "--porcelain")
    warning = ("WARNING: there are uncommitted changes, so this build is not exactly commit "
               f"{commit}. Commit first if you want to find this version again.")
    if changed:
        print(warning, flush=True)
        commit += "-uncommitted"

    folder = BUILDS / ("WindowsDevelopment" if dev else "Windows")
    archive = BUILDS / f"ProjectLantern-{date}-{commit}{'-development' if dev else ''}.zip"
    # Start clean, so that nothing old can end up in the zip and a failed build leaves no zip behind.
    archive.unlink(missing_ok=True)
    if folder.exists():
        shutil.rmtree(folder)

    method = "Lantern.Editor.PlaytestBuild." + ("Development" if dev else "Release")
    exe = folder / f"{NAME}.exe"
    settings = project_settings()
    try:
        code = subprocess.run([sys.executable, str(ROOT / "tools/unity.py"), "run", "./game", "--",
                               "-buildTarget", "win64", "-executeMethod", method, "-lanternExe", str(exe)],
                              cwd=ROOT).returncode
    finally:
        put_back(settings)
    if code != 0 or not exe.exists():
        sys.exit(f"THE BUILD FAILED (exit {code}). No zip was made. "
                 "Search game/Logs/Editor.log for 'error'.")

    for path in folder.rglob("*"):
        # A development build also has .pdb files for debugging, which name the folder it was built in.
        if path.name.lower() in STEAM_FILES or path.suffix == ".pdb":
            path.unlink()
    remove_pc_paths(folder)
    (folder / "PLAY-ME.txt").write_text(PLAY_ME.format(date=date, commit=commit), encoding="utf-8")
    (folder / "THIRD-PARTY-NOTICES.txt").write_text(notices(), encoding="utf-8")

    # Zip under another name first, so that an interrupted run cannot leave half a zip.
    partial = archive.with_suffix(".partial")
    size = 0
    with zipfile.ZipFile(partial, "w", zipfile.ZIP_DEFLATED) as packed:
        for path in sorted(folder.rglob("*")):
            inside = path.relative_to(folder)
            if path.is_file() and not do_not_ship(inside):
                packed.write(path, pathlib.Path(NAME) / inside)
                size += path.stat().st_size
    partial.replace(archive)

    if changed:
        print(warning)
    if dev:
        print("This is a development build. Do not give it to friends.")
    print(f"Zip: {archive}")
    print(f"Size: {archive.stat().st_size / 1e6:.0f} MB zipped, {size / 1e6:.0f} MB unzipped. "
          f"Time: {time.monotonic() - started:.0f} seconds.")


if __name__ == "__main__":
    main()
