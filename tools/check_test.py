"""Proves that every check in check.py can fail: breaks one thing at a time in a temporary copy.

  python tools/check_test.py --library PATH      a Library folder made by Unity; only read
"""
import argparse
import pathlib
import random
import re
import shutil
import subprocess
import sys
import tempfile
import wave

ROOT = pathlib.Path(__file__).resolve().parent.parent
RUNTIME = "game/Assets/Lantern/Runtime/"
RULES = "game/Assets/Lantern/Rules/World.cs"
RESOURCES = "game/Assets/Lantern/Resources/"


def add(path, text):
    return lambda copy: (copy / path).write_text((copy / path).read_text(encoding="utf-8") + text, encoding="utf-8")


def swap(path, old, new):
    def change(copy):
        content = (copy / path).read_text(encoding="utf-8")
        assert old in content, f"{path} no longer holds {old}"
        (copy / path).write_text(content.replace(old, new, 1), encoding="utf-8")
    return change


def delete(path):
    return lambda copy: (copy / path).unlink()


def same_guid(copy):
    guid = re.search("guid: (.*)", (copy / RUNTIME / "MenuUi.cs.meta").read_text())[1]
    meta = copy / RUNTIME / "UiText.cs.meta"
    meta.write_text(re.sub("guid: .*", f"guid: {guid}", meta.read_text()))


def picture(copy):
    return next(iter(sorted((copy / "game/Assets").rglob("*.png"))))


def damage(path, how):
    """Changes the bytes of a file, as a crash would."""
    def change(copy):
        file = path(copy) if callable(path) else copy / path
        file.write_bytes(how(file.read_bytes()))
    return change


def half(data):
    return data[:len(data) // 2]


def zero_end(data):
    return data[:len(data) // 2] + bytes(len(data) - len(data) // 2)


def zeros(data):
    return bytes(len(data))


# The project may hold no such files, so the copy gets a good one of each.
WAV, TGA = "docs/check.wav", "docs/check.tga"


def add_samples(copy):
    noise = random.Random(1)
    with wave.open(str(copy / WAV), "wb") as sound:
        sound.setnchannels(1)
        sound.setsampwidth(2)
        sound.setframerate(44100)
        sound.writeframes(noise.randbytes(8000))
    # 32 by 32 pixels of 4 bytes, not compressed.
    (copy / TGA).write_bytes(bytes([0, 0, 2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 32, 0, 32, 0, 32, 8]) + noise.randbytes(4096))


def pointer(copy):
    picture(copy).write_text(f"version https://git-lfs.github.com/spec/v1\noid sha256:{'0' * 64}\nsize 9\n")


def big_file(copy):
    with open(copy / "docs/big.bin", "wb") as file:
        file.truncate(51_000_000)
    subprocess.run(["git", "add", "docs/big.bin"], cwd=copy, check=True, capture_output=True)


# What is broken, which check must fail, a word it must say, and how to break it.
BREAKS = [
    ("game code", "compile", "error CS", add(RUNTIME + "UiText.cs", "\nclass Broken { int x = nothing; }\n")),
    ("Steam code", "compile", "error CS", add(RUNTIME + "Steam/SteamService.cs", "\nclass Broken { int x = nothing; }\n")),
    ("Editor code", "compile", "error CS", add("game/Assets/Lantern/Editor/PlaytestBuild.cs", "\nclass Broken { int x = nothing; }\n")),
    ("test code", "compile", "error CS", add("game/Assets/Lantern/Tests/PlayMode/MenuTests.cs", "\nclass Broken { int x = nothing; }\n")),
    ("rules", "compile", "error CS", add(RULES, "\nclass Broken { int x = nothing; }\n")),
    ("rules that use the engine", "compile", "error CS", add(RULES, "\nclass Broken { UnityEngine.Vector2 x; }\n")),
    ("a test of rules", "compile", "error CS", add("game/Assets/Lantern/Tests/Rules/WorldTests.cs", "\nclass Broken { int x = nothing; }\n")),
    ("other package versions", "compile", "NOT CHECKED", add("game/Packages/packages-lock.json", "x")),
    ("an asset without .meta", "meta", "has no .meta", delete(RUNTIME + "UiText.cs.meta")),
    ("a .meta without its asset", "meta", "asset is gone", delete(RUNTIME + "UiText.cs")),
    ("two assets with one GUID", "meta", "same GUID", same_guid),
    ("a prefab pointing at nothing", "references", "which nothing has",
     add(RESOURCES + "LanternSpirit.prefab", "\n  m_Broken: {fileID: 1, guid: 0123456789abcdef0123456789abcdef, type: 3}\n")),
    ("a deleted script still used", "references", "which nothing has", lambda copy: [
        (copy / RUNTIME / "LanternSpirit.cs").unlink(), (copy / RUNTIME / "LanternSpirit.cs.meta").unlink()]),
    ("a scene in the build that is gone", "references", "is gone",
     swap("game/ProjectSettings/EditorBuildSettings.asset", ".unity", "Gone.unity")),
    ("a Resources file that is gone", "resources", "no Resources file", delete(RESOURCES + "Controls.txt")),
    ("a wrong Resources path", "resources", "no Resources file",
     swap(RUNTIME + "Combat/CombatSettings.cs", '("CombatSettings")', '("CombatSetting")')),
    ("an LFS pointer instead of a picture", "lfs", "LFS pointer", pointer),
    ("a picture that is no picture", "lfs", "not a real", lambda copy: picture(copy).write_bytes(b"broken")),
    ("a picture cut in half", "lfs", "is cut off", damage(picture, half)),
    ("a picture that ends in zeros", "lfs", "is damaged", damage(picture, zero_end)),
    ("a sound cut in half", "lfs", "is cut off", damage(WAV, half)),
    ("a sound that ends in zeros", "lfs", "ends in zeros", damage(WAV, zero_end)),
    ("a .tga full of zeros", "lfs", "only zeros", damage(TGA, zeros)),
    ("a .tga cut in half", "lfs", "is cut off", damage(TGA, half)),
    ("a cut .json", "lfs", "not whole JSON", damage(RESOURCES + "Figures/body-wick-wick.json", half)),
    ("an emptied file", "lfs", "is empty", damage(RUNTIME + "UiText.cs", lambda data: b"")),
    ("a .asset with zeros in it", "lfs", "zero bytes", damage(RESOURCES + "CombatSettings.asset", zeros)),
    ("a .prefab with zeros in it", "lfs", "zero bytes", damage(RESOURCES + "LanternSpirit.prefab", zero_end)),
    ("a .unity with zeros in it", "lfs", "zero bytes", damage("game/Assets/Lantern/Scenes/Playable.unity", zero_end)),
    ("a .json with zeros in it", "lfs", "zero bytes", damage(RESOURCES + "Figures/body-wick-wick.json", zero_end)),
    ("a .meta with zeros in it", "lfs", "zero bytes", damage(RUNTIME + "UiText.cs.meta", zero_end)),
    ("a .cs with zeros in it", "lfs", "zero bytes", damage(RUNTIME + "UiText.cs", zero_end)),
    ("a file over 50 MB", "sizes", "51 MB", big_file),
    ("an unknown {word} in PLAY-ME", "playme", "", swap("tools/build.py", "START\n", "START {{word}}\n")),
    ("a control without its keys", "playme", "two or three parts", swap(RESOURCES + "Controls.txt", "Jump | Space | South button (A)", "Jump")),
    ("a licence that is gone", "playme", "licence of", delete("game/Assets/ThirdParty/FishySteamworks/LICENSE.txt")),
]


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("--library", type=pathlib.Path, default=ROOT / "game/Library")
    library = parser.parse_args().library.resolve()
    listed = subprocess.run(["git", "ls-files", "-z", "--cached", "--others", "--exclude-standard"], cwd=ROOT,
                            capture_output=True, encoding="utf-8", check=True).stdout.split("\0")
    files = [path for path in listed if path and (ROOT / path).is_file()]
    wrong = 0
    with tempfile.TemporaryDirectory(ignore_cleanup_errors=True) as folder:
        copy = pathlib.Path(folder) / "copy"

        def check(only):
            run = subprocess.run([sys.executable, str(copy / "tools/check.py"), "--library", str(library), "--only", only],
                                 capture_output=True, encoding="utf-8", errors="replace")
            return run.returncode, run.stdout + run.stderr

        def git(*args):
            subprocess.run(["git", "-c", "user.name=check", "-c", "user.email=check@example.invalid", *args],
                           cwd=copy, check=True, capture_output=True)

        for path in files:
            (copy / path).parent.mkdir(parents=True, exist_ok=True)
            shutil.copyfile(ROOT / path, copy / path)
        add_samples(copy)
        git("init", "-q")
        git("add", "-A")
        git("commit", "-qm", "copy")

        code, said = check("compile,meta,references,resources,lfs,sizes,playme")
        print("ok      the unbroken copy passes" if code == 0 else f"WRONG   the unbroken copy fails:\n{said}", flush=True)
        wrong += code != 0
        for what, only, word, change in BREAKS:
            change(copy)
            code, said = check(only)
            caught = code == 1 and word in said and "Traceback" not in said
            wrong += not caught
            print(f"caught  {what} ({only})" if caught else f"MISSED  {what} ({only}), exit {code}:\n{said}", flush=True)
            git("reset", "-q", "--hard")
            git("clean", "-qfd")
    print(f"{wrong} of {len(BREAKS) + 1} went wrong." if wrong else f"All {len(BREAKS)} faults were caught.")
    return 1 if wrong else 0


if __name__ == "__main__":
    sys.exit(main())
