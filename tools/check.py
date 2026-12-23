"""Checks everything about the game that can be checked without Unity. It never starts Unity.

  python tools/check.py                          uses this folder's own game/Library
  python tools/check.py --library PATH           uses the Library folder of another copy of the project
  python tools/check.py --library PATH --only compile,meta

A fresh clone has no game/Library: Unity makes it on the first import. It holds the packages and the
compiler's settings, so without one the check cannot pass. The Library folder is only read.

Exit code 0: every check passed. 1: something is wrong, or could not be checked.
It cannot show that the game works: FishNet's code step, values set in the Editor, layout, sound,
timing and feel all need Unity.
"""
import argparse
import hashlib
import json
import pathlib
import re
import subprocess
import sys
import tempfile
import zlib

sys.dont_write_bytecode = True
import build  # noqa: E402

ROOT = pathlib.Path(__file__).resolve().parent.parent
GAME = ROOT / "game"
ASSETS = GAME / "Assets"
BIGGEST_MB = 50

# Files of these kinds are text and can point at other files by GUID.
POINTING = {".unity", ".prefab", ".asset", ".mat", ".controller", ".anim", ".overridecontroller", ".mixer",
            ".spriteatlas", ".spriteatlasv2", ".physicsmaterial2d", ".rendertexture", ".playable", ".lighting",
            ".asmdef", ".asmref", ".meta"}
# What is built into the Editor has numbers like 0000000000000000f000000000000000.
BUILT_IN = re.compile(r"0000000000000000[0-9a-f]0{15}")
GUID = re.compile(r"\bguid:\s*([0-9a-f]{32})\b", re.IGNORECASE)

# Unity's 2D template came with these. Its render pipeline no longer reads the fields they are in.
LEFTOVERS = {"game/Assets/Settings/Renderer2D.asset": {
    "03cfc4915c15d504a9ed85ecc404e607", "19349a0f9a7ed4c48a27445bcf92e5e1", "24ec0e140fb444a44ab96ee80844e18e",
    "53a11f4ebaebf4049b3638ef78dc9664", "5688ab254e4c0634f8d6c8e0792331ca", "57d7c4c16e2765b47a4d2069b311bffe",
    "77774d9009bb81447b048c907d4c6273", "8f96cd657dc40064aa21efcc7e50a2e7", "ce09d4a80b88c5a4eb9768fab4f1ee00",
    "de02b375720b5c445afe83cd483bedf3", "e5c6678ed2aaa91408dd3df699057aae"}}

# How a real file of each kind starts. An LFS pointer, or a cut-off file, starts with something else.
STARTS = {".png": [b"\x89PNG\r\n\x1a\n"], ".jpg": [b"\xff\xd8\xff"], ".jpeg": [b"\xff\xd8\xff"],
          ".gif": [b"GIF8"], ".wav": [b"RIFF"], ".ogg": [b"OggS"], ".mp3": [b"ID3", b"\xff\xfb", b"\xff\xf3", b"\xff\xf2"],
          ".ttf": [b"\0\1\0\0", b"true"], ".otf": [b"OTTO"], ".psd": [b"8BPS"], ".zip": [b"PK"], ".dll": [b"MZ"]}


class NotChecked(Exception):
    """A check that could not be made. It counts as a failure."""


def name(path):
    path = pathlib.Path(path)
    return path.relative_to(ROOT).as_posix() if path.is_relative_to(ROOT) else str(path)


def git(*args):
    return subprocess.run(["git", *args], cwd=ROOT, capture_output=True, encoding="utf-8", errors="replace")


def tracked():
    listed = git("ls-files", "-z")
    if listed.returncode != 0:
        raise NotChecked("git ls-files failed: " + listed.stderr.strip())
    return [ROOT / path for path in listed.stdout.split("\0") if path]


# ---- Compiling ----

def assemblies():
    """Each .asmdef under Assets with the .cs files that belong to it: those with no nearer .asmdef."""
    homes = {path.parent: path for path in ASSETS.rglob("*.asmdef")}
    sources = {path: [] for path in homes.values()}
    stray = []
    for source in sorted(ASSETS.rglob("*.cs")):
        home = next((homes[folder] for folder in source.parents if folder in homes), None)
        (sources[home] if home else stray).append(source)
    return sources, stray


def in_order(definitions):
    """Those that others refer to come first."""
    left, done = dict(definitions), []
    while left:
        ready = [title for title, (_, needs) in left.items() if not any(need in left for need in needs)]
        if not ready:
            raise NotChecked("these .asmdef files refer to each other in a circle: " + ", ".join(left))
        done += ready
        for title in ready:
            del left[title]
    return done


def compiler(editor):
    version = re.search(r"m_EditorVersion: (\S+)", (GAME / "ProjectSettings/ProjectVersion.txt").read_text())[1]
    data = editor or pathlib.Path(f"C:/Program Files/Unity/Hub/Editor/{version}/Editor/Data")
    found = sorted(data.glob("DotNetSdk/sdk/*/Roslyn/bincore/csc.dll"))
    if not found:
        raise NotChecked(f"no compiler in {data}. Give the Editor's Data folder with --editor.")
    return [str(data / "DotNetSdk/dotnet.exe"), str(found[-1]), "/nostdlib", "/noconfig", "/nologo"]


def check_library_fits(library):
    """The Library must come from a project with the same packages, or it answers for other code than ours."""
    for path in ("Packages/packages-lock.json", "ProjectSettings/ProjectVersion.txt"):
        theirs, ours = library.parent / path, GAME / path
        if not theirs.exists() or theirs.read_text().split() != ours.read_text().split():
            raise NotChecked(f"{library} belongs to a project with another {path}. Use a newer Library.")


def settings_of(title, content, library):
    """The compiler's settings that Unity last used for this assembly."""
    # Rules must do without the engine. Their settings are made here from the game's, with .NET alone, so that
    # nothing slips in, whatever the Library remembers.
    alone = content.get("noEngineReferences", False)
    wanted = "Lantern" if alone else title
    made = sorted(library.glob(f"Bee/artifacts/*/{wanted}.rsp"), key=lambda p: p.stat().st_mtime)
    if not made:
        raise NotChecked(f"{library} has no compiler settings for {wanted}. Use a newer Library.")
    lines = made[-1].read_text(encoding="utf-8-sig").splitlines()
    if not alone:
        return lines
    lines = [line for line in lines if not re.match(r"[-/](r|reference|analyzer|additionalfile):", line)
             or re.match(r"[-/]r", line) and "/Data/NetStandard/" in line.replace("\\", "/")]
    for dll in content.get("precompiledReferences", []):
        found = sorted(library.glob(f"PackageCache/com.unity.ext.nunit@*/*/unity-custom/{dll}"))
        if not found:
            raise NotChecked(f"{title} uses {dll}, which is not in Unity's NUnit package in {library}.")
        lines.append(f'-r:"{found[-1]}"')
    return lines


def compile_code(options):
    """All game, Steam, Editor and test code compiles"""
    library = need_library(options)
    check_library_fits(library)
    sources, stray = assemblies()
    problems = [f"{name(path)}: belongs to no .asmdef" for path in stray]
    definitions, contents = {}, {}
    for path in sources:
        content = json.loads(path.read_text(encoding="utf-8-sig"))
        definitions[content["name"]] = (path, content.get("references", []))
        contents[content["name"]] = content

    command, errors, count = compiler(options.editor), 0, 0
    with tempfile.TemporaryDirectory() as out:
        out = pathlib.Path(out)
        broken = set()
        for title in in_order(definitions):
            path, needs = definitions[title]
            if broken & set(needs):
                problems.append(f"{title}: not compiled, because it uses one that failed")
                broken.add(title)
                continue
            lines, given = [], set()
            for line in settings_of(title, contents[title], library):
                if line.strip('"').endswith(".cs") or re.match(r"[-/](out|refout|pdb):", line):
                    continue
                reference = re.fullmatch(r'[-/]r(?:eference)?:"?(.*?/)?([^/"]+?)(?:\.ref)?\.dll"?', line.replace("\\", "/"))
                if reference:
                    given.add(reference[2])
                    # Ours, freshly compiled, instead of what the Library remembers.
                    if reference[2] in definitions:
                        if reference[2] not in needs:
                            continue
                        line = f'-r:"{out / (reference[2] + ".dll")}"'
                lines.append(line)
            for need in needs:
                if need not in given and contents.get(need, {}).get("noEngineReferences"):
                    # A rules assembly can be newer than the Library: nothing in it comes from Unity.
                    lines.append(f'-r:"{out / (need + ".dll")}"')
                elif need not in given:
                    raise NotChecked(f"{title} refers to {need}, which the Library does not know yet. Use a newer Library.")
            lines += [f'"{source}"' for source in sources[path]] + [f'-out:"{out / (title + ".dll")}"']
            settings = out / f"{title}.rsp"
            settings.write_text("\n".join(lines), encoding="utf-8")
            run = subprocess.run([*command, f"@{settings}"], cwd=library.parent, capture_output=True,
                                 encoding="utf-8", errors="replace")
            found = sorted({line.strip() for line in (run.stdout + run.stderr).splitlines() if re.search(r"\berror\b", line)})
            count += len(sources[path])
            if run.returncode != 0 or found:
                errors += len(found)
                broken.add(title)
                problems += found or [f"{title}: the compiler stopped with exit code {run.returncode}"]
    return problems, f"{count} files in {len(definitions)} assemblies, {errors} errors"


# ---- Files and references ----

def assets():
    """What Unity imports: not hidden files, nor names ending in ~."""
    for path in ASSETS.rglob("*"):
        if not any(part.startswith(".") or part.endswith("~") for part in path.relative_to(ASSETS).parts):
            yield path


def own_guid(meta):
    # The prefix lets Windows open the packages' very long paths.
    with open(f"\\\\?\\{meta}", encoding="utf-8", errors="replace") as file:
        found = re.search(r"^guid: ([0-9a-f]{32})\s*$", file.read(), re.MULTILINE)
    return found[1] if found else None


def check_metas(options):
    """Every asset has one .meta file with its own GUID"""
    problems, owners = [], {}
    everything = list(assets())
    metas = {path for path in everything if path.suffix == ".meta"}
    for path in everything:
        if path.suffix != ".meta" and path.with_name(path.name + ".meta") not in metas:
            problems.append(f"{name(path)}: has no .meta file")
    for meta in sorted(metas):
        if not meta.with_suffix("").exists():
            problems.append(f"{name(meta)}: its asset is gone")
        guid = own_guid(meta)
        if guid is None:
            problems.append(f"{name(meta)}: has no valid GUID")
        elif guid in owners:
            problems.append(f"{name(meta)}: has the same GUID as {name(owners[guid])}")
        else:
            owners[guid] = meta
    if options.library:
        for guid, meta in package_guids(options.library).items():
            if guid in owners:
                problems.append(f"{name(owners[guid])}: has the same GUID as {meta.name} in a package")
    return problems, f"{len(metas)} .meta files"


def package_guids(library):
    if not hasattr(package_guids, "known"):
        folders = [library / "PackageCache", GAME / "Packages"]
        # Unity skips folders ending in ~.
        package_guids.known = {guid: meta for folder in folders for meta in folder.rglob("*.meta")
                               if not any(part.endswith("~") for part in meta.parts) and (guid := own_guid(meta))}
    return package_guids.known


def check_references(options):
    """Everything that scenes, prefabs and assets point at exists"""
    packages = package_guids(need_library(options))
    ours = {own_guid(path) for path in assets() if path.suffix == ".meta"}
    problems, count, leftovers = [], 0, 0
    for path in [*assets(), *(GAME / "ProjectSettings").glob("*.asset")]:
        if path.suffix.lower() not in POINTING or not path.is_file():
            continue
        text = path.read_text(encoding="utf-8", errors="replace")
        used = set(GUID.findall(text)) | set(re.findall(r"\bGUID:([0-9a-f]{32})", text))
        for guid in sorted(used):
            count += 1
            if guid in LEFTOVERS.get(name(path), ()):
                leftovers += 1
            elif guid not in ours and guid not in packages and not BUILT_IN.fullmatch(guid) and int(guid, 16) != 0:
                problems.append(f"{name(path)}: points at {guid}, which nothing has")
    scenes = GAME / "ProjectSettings/EditorBuildSettings.asset"
    for scene in re.findall(r"^\s+path: (.+)$", scenes.read_text(encoding="utf-8"), re.MULTILINE):
        count += 1
        if not (GAME / scene.strip()).is_file():
            problems.append(f"{name(scenes)}: the scene {scene.strip()} is gone")
    return problems, f"{count} references, {leftovers} of them dead but unused by Unity (LEFTOVERS)"


def check_resources(options):
    """Every path written out in Resources.Load exists"""
    there = set()
    for path in assets():
        parts = path.relative_to(ASSETS).parts
        if path.is_file() and path.suffix != ".meta" and "Resources" in parts:
            after = len(parts) - parts[::-1].index("Resources")
            there.add(pathlib.PurePosixPath(*parts[after:]).with_suffix("").as_posix())

    problems, count, unknown = [], 0, []
    for path in sorted(ASSETS.rglob("*.cs")):
        text = path.read_text(encoding="utf-8-sig")
        constants = dict(re.findall(r'\bconst\s+string\s+(\w+)\s*=\s*"([^"]*)"\s*;', text))
        for call in re.finditer(r"\bResources\.Load(?:Async)?\s*(?:<[^>()]*>)?\s*\(\s*([^(),]*)", text):
            pieces = [piece.strip() for piece in call[1].split("+")]
            where = f"{name(path)}:{text.count(chr(10), 0, call.start()) + 1}"
            values = [piece[1:-1] if re.fullmatch(r'"[^"]*"', piece) else constants.get(piece) for piece in pieces]
            if None in values:
                unknown.append(where)
                continue
            count += 1
            if "".join(values) not in there:
                problems.append(f'{where}: there is no Resources file "{"".join(values)}"')
    note = f"; {len(unknown)} built while playing, not checked: {', '.join(unknown)}" if unknown else ""
    return problems, f"{count} paths{note}"


# ---- The repository ----

def png_fault(data):
    """Reads every piece of a picture. Each piece ends with a checksum, so damage anywhere shows."""
    at, kind = 8, b""
    while kind != b"IEND":
        size, kind = int.from_bytes(data[at:at + 4], "big"), data[at + 4:at + 8]
        end = at + 12 + size
        if end > len(data):
            return "is cut off"
        if zlib.crc32(data[at + 4:end - 4]) != int.from_bytes(data[end - 4:end], "big"):
            return f"is damaged at byte {at}"
        at = end
    return "has something after its end" if at != len(data) else ""


def wav_fault(data):
    if data[8:12] != b"WAVE":
        return "is not a real .wav file"
    if int.from_bytes(data[4:8], "little") + 8 > len(data):
        return "is cut off"
    at, found = 12, set()
    while at + 8 <= len(data):
        kind, size = data[at:at + 4], int.from_bytes(data[at + 4:at + 8], "little")
        if at + 8 + size > len(data):
            return "is cut off"
        if size > 0:
            found.add(kind)
        at += 8 + size + size % 2
    return "" if {b"fmt ", b"data"} <= found else "holds no sound"


def tga_fault(data):
    wide, high = int.from_bytes(data[12:14], "little"), int.from_bytes(data[14:16], "little")
    if len(data) < 18 or data[2] not in (1, 2, 3, 9, 10, 11) or not wide or not high:
        return "is not a real .tga file"
    # Kinds 1 to 3 are not compressed, so their length is known.
    colours = int.from_bytes(data[5:7], "little") * ((data[7] + 7) // 8) if data[1] else 0
    needed = 18 + data[0] + colours + wide * high * ((data[16] + 7) // 8)
    return "is cut off" if data[2] <= 3 and len(data) < needed else ""


FAULTS = {".png": png_fault, ".wav": wav_fault, ".tga": tga_fault}


def binary_fault(path, data, committed):
    kind = path.suffix.lower()
    if data.startswith(b"version https://git-lfs"):
        return "is only an LFS pointer. Run: git lfs pull"
    if not data.strip(b"\0"):
        return "is empty or holds only zeros"
    if kind in STARTS and not any(data.startswith(real) for real in STARTS[kind]):
        return f"is not a real {kind} file"
    if kind in FAULTS and (fault := FAULTS[kind](data)):
        return fault
    # A crash can leave zeros at the end. In a sound that is also silence, so ask what was committed.
    if data.endswith(bytes(512)) and committed.get(name(path), hashlib.sha256(data).hexdigest()) != hashlib.sha256(data).hexdigest():
        return "ends in zeros and is not the committed file. If the change is yours, commit it"
    return ""


def text_fault(path, data):
    if not data and path.name != ".gitkeep":
        return "is empty"
    if b"\0" in data:
        return "is text but holds zero bytes, as a crash leaves behind"
    if path.suffix.lower() in (".json", ".asmdef", ".inputactions"):
        try:
            json.loads(data.decode("utf-8-sig"))
        except ValueError as why:
            return f"is not whole JSON: {why}"
    return ""


def check_lfs(options):
    """Every file is there and undamaged: pictures and sounds are real and whole, text holds no zero bytes"""
    attributes = (ROOT / ".gitattributes").read_text(encoding="utf-8")
    binary = {kind.lower() for kind in re.findall(r"^\*(\.\w+)\s.*filter=lfs", attributes, re.MULTILINE)}
    listed = re.findall(r"^([0-9a-f]{64}) [*-] (.+)$", git("lfs", "ls-files", "--long").stdout, re.MULTILINE)
    committed = {path: oid for oid, path in listed}

    problems, binaries, texts = [], 0, 0
    for path in tracked():
        if not path.is_file():
            problems.append(f"{name(path)}: is in git but not on disk")
            continue
        data = path.read_bytes()
        if path.suffix.lower() in binary:
            binaries += 1
            fault = binary_fault(path, data, committed)
        else:
            texts += 1
            fault = text_fault(path, data)
        if fault:
            problems.append(f"{name(path)}: {fault}")
    fsck = git("lfs", "fsck")
    if fsck.returncode != 0:
        problems.append("git lfs fsck: " + " / ".join((fsck.stdout + fsck.stderr).strip().splitlines()[:5]))
    return problems, f"{binaries} binary and {texts} text files"


def check_sizes(options):
    """No file is over 50 MB"""
    sizes = {path: path.stat().st_size for path in tracked() if path.is_file()}
    problems = [f"{name(path)}: {size / 1e6:.0f} MB" for path, size in sizes.items() if size > BIGGEST_MB * 1e6]
    return problems, f"{len(sizes)} files, {sum(sizes.values()) / 1e6:.0f} MB in all"


def check_play_me(options):
    """The zip's PLAY-ME text and licence notices can be made"""
    problems = []
    rows = [line for line in build.CONTROLS.read_text(encoding="utf-8").splitlines() if line.strip() and not line.startswith("#")]
    for row in rows:
        cells = [cell.strip() for cell in row.split("|")]
        if len(cells) not in (2, 3) or "" in cells:
            problems.append(f'{name(build.CONTROLS)}: "{row}" needs two or three parts, none empty')
    if len(rows) < 5:
        problems.append(f"{name(build.CONTROLS)}: only {len(rows)} controls")
    # A broken row would stop the text from being made at all.
    if not problems:
        left = re.findall(r"\{\w*\}", build.play_me("2000-01-01", "abc1234"))
        if left:
            problems.append(f"PLAY-ME.txt still holds {', '.join(left)}")
    library = need_library(options)
    for title, pattern in build.NOTICES.items():
        inside = pattern.removeprefix("Library/")
        found = list((library if inside != pattern else GAME).glob(inside))
        if len(found) != 1:
            problems.append(f"licence of {title}: expected one file, found {len(found)}")
    return problems, f"{len(rows)} controls, {len(build.NOTICES)} licences"


CHECKS = {"compile": compile_code, "meta": check_metas, "references": check_references,
          "resources": check_resources, "lfs": check_lfs, "sizes": check_sizes, "playme": check_play_me}


def need_library(options):
    if options.library is None:
        raise NotChecked("needs a Library folder. Give one from another copy of the project with --library.")
    return options.library


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("--library", type=pathlib.Path, help="a Library folder that Unity made; only read")
    parser.add_argument("--editor", type=pathlib.Path, help="the Editor's Data folder, if not in the usual place")
    parser.add_argument("--only", help="some of the checks: " + ",".join(CHECKS))
    options = parser.parse_args()
    if options.library is None and (GAME / "Library").is_dir():
        options.library = GAME / "Library"
    if options.library is not None:
        options.library = options.library.resolve()
        if not (options.library / "PackageCache").is_dir():
            parser.error(f"{options.library} is not a Library folder made by Unity")
    chosen = options.only.split(",") if options.only else list(CHECKS)
    if unknown := [title for title in chosen if title not in CHECKS]:
        parser.error("no such check: " + ", ".join(unknown))

    changed = git("status", "--porcelain").stdout.strip()
    print(f"Commit {git('rev-parse', '--short', 'HEAD').stdout.strip()}{', WITH UNCOMMITTED CHANGES' if changed else ''}")
    failed = 0
    for title in chosen:
        try:
            problems, summary = CHECKS[title](options)
            state = "FAILED" if problems else "ok"
        except NotChecked as why:
            problems, summary, state = [], str(why), "NOT CHECKED"
        failed += state != "ok"
        print(f"{state:<12}{title:<11} {CHECKS[title].__doc__}: {summary}", flush=True)
        for problem in problems[:30]:
            print(f"            - {problem}")
        if len(problems) > 30:
            print(f"            - and {len(problems) - 30} more")
    skipped = len(CHECKS) - len(set(chosen))
    if failed:
        print(f"{failed} of {len(chosen)} checks did not pass.")
    else:
        print(f"All {len(chosen)} checks passed" + (f"; {skipped} were left out." if skipped else ". The game itself has not been run."))
    return 1 if failed else 0


if __name__ == "__main__":
    sys.exit(main())
