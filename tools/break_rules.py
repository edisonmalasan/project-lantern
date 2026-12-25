"""Takes each rule out once and shows which test notices.

  python tools/break_rules.py tools/rules/breaks/bag.toml             all of the list
  python tools/break_rules.py tools/rules/breaks/bag.toml --part 2/6  every sixth of it, beginning with the second
  python tools/break_rules.py --fits                                  only whether every change of every list still finds its text

Long lists belong on GitHub's machines, started by hand when QA has passed the branch: see .github/workflows/breaks.yml.
A list holds one [[break]] for each change:

  [[break]]
  name = "a favourite is not thrown"
  file = "game/Assets/Lantern/Rules/Bag.cs"
  old = ' || favourites[place])'      # must be in the file exactly once; '''...''' may span lines
  new = ')'

Some tests fail whatever is changed, such as one that compares a whole made World with a fixed number. They would
make every rule look tested. Name them once, above the first [[break]], and they are left out:

  does_not_count = ["TheSameSeedGivesTheSameWorldForEver"]

Exit code 0: a test failed for every change. Not 0: a change went unnoticed, was not found exactly once, or did not
compile, or the tests fail even without a change.
"""
import argparse
import os
import pathlib
import re
import signal
import subprocess
import sys
import time
import tomllib

import rules

LISTS = "tools/rules/breaks"
TESTS = "game/Assets/Lantern/Tests/Rules"
ROOT = pathlib.Path(__file__).resolve().parent.parent
# In seconds: how long the tests may take without a change. With one they get three times what they took without it, and
# at least AT_LEAST. A fixed limit was once shorter than the tests themselves: then every change counts as noticed.
UNCHANGED, AT_LEAST = 1200, 480
STOPPED = "\nstopped: too long"


def run_tests(limit):
    """What rules.py says. It ends in STOPPED if that took longer than the limit."""
    settings = {**os.environ, "TreatWarningsAsErrors": "false"}  # A change may leave unused code behind.
    # On Windows the lists are short, and the PC has no memory for four at once.
    run = subprocess.Popen([sys.executable, ROOT / "tools/rules.py", *([] if os.name == "nt" else ["--together"])], env=settings,
                           text=True, encoding="utf-8", errors="replace", stdout=subprocess.PIPE, stderr=subprocess.STDOUT,
                           start_new_session=os.name != "nt")
    try:
        said = run.communicate(timeout=limit)[0]
        return said + f"\nexit {run.returncode}"
    except subprocess.TimeoutExpired:
        # Its .NET too, or it would go on for ever.
        if os.name == "nt":
            subprocess.run(["taskkill", "/T", "/F", "/PID", str(run.pid)], capture_output=True)
        else:
            os.killpg(run.pid, signal.SIGKILL)
        return run.communicate()[0] + STOPPED


def judge(said, does_not_count=()):
    """(noticed, by what)"""
    errors = re.findall(r"error (?:CS|MSB|NU)\d+[^\[\n]*", said)
    if errors:
        return False, "DOES NOT COMPILE: " + errors[0].strip()
    # With test cases, one name for all of them.
    failed = list(dict.fromkeys(re.sub(r"\(.*", "", name) for name in re.findall(r"^  Failed (.*?) \[", said, re.M)))
    counted = [name for name in failed if name not in does_not_count]
    if failed and not counted and not said.endswith(STOPPED):
        return False, "NOT NOTICED, only by " + ", ".join(failed)
    failed = counted
    if failed:
        return True, ", ".join(failed[:3]) + (f" and {len(failed) - 3} more" if len(failed) > 3 else "")
    # It may have waited for its turn all the time, or for a download. That says nothing about the change.
    if said.endswith(STOPPED) and rules.BEGIN in said:
        return True, "the tests never end"
    if "Test host process crashed" in said:
        return True, "the test run crashes"
    if re.search(r"^Passed!", said, re.M) and said.endswith("exit 0"):
        return False, "NOT NOTICED"
    return False, "NO RESULT: " + said.strip()[-300:].replace("\n", " ")


def misfit(change, root):
    """Why this change cannot be made, or None."""
    path = root / change["file"]
    if not path.is_file():
        return "NO SUCH FILE"
    found = path.read_text(encoding="utf-8").count(change["old"])
    if found != 1:
        return f"OLD TEXT FOUND {found} TIMES"
    return "CHANGES NOTHING" if change["old"] == change["new"] else None


def fits(root):
    lists = sorted((root / LISTS).glob("*.toml"))
    count = wrong = 0
    for path in lists:
        for change in tomllib.loads(path.read_text(encoding="utf-8"))["break"]:
            count += 1
            why = misfit(change, root)
            if why:
                wrong += 1
                print(f"{path.stem}: {change['name']}: {why} in {change['file']}")
    print(f"{count - wrong} of {count} changes in {len(lists)} lists find their text.")
    return 1 if wrong or not count else 0


def try_one(change, root, run, limit, does_not_count):
    why = misfit(change, root)
    if why:
        return False, why
    path = root / change["file"]
    before = path.read_bytes()
    text = before.decode("utf-8")
    ends = "\r\n" if "\r\n" in text else "\n"
    text = text.replace("\r\n", "\n")
    try:
        path.write_bytes(text.replace(change["old"], change["new"]).replace("\n", ends).encode("utf-8"))
        return judge(run(limit), does_not_count)
    finally:
        path.write_bytes(before)


def main(arguments=None, root=ROOT, run=run_tests):
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("list", type=pathlib.Path, nargs="?")
    parser.add_argument("--fits", action="store_true")
    parser.add_argument("--part", default="1/1")
    options = parser.parse_args(arguments)
    if options.fits:
        return fits(root)
    if options.list is None:
        parser.error("Which list?")
    part, parts = map(int, options.part.split("/"))
    the_list = tomllib.loads(options.list.read_text(encoding="utf-8"))
    # A name that is spelled wrong would let its test count after all.
    tests = "\n".join(path.read_text(encoding="utf-8") for path in (root / TESTS).rglob("*.cs"))
    unknown = [name for name in the_list.get("does_not_count", ())
               if not re.search(rf'\bvoid {re.escape(name)}\(|TestName = "{re.escape(name)}"', tests)]
    if unknown:
        print("does_not_count names no test:", ", ".join(unknown))
        return 2
    changes = the_list["break"][part - 1::parts]
    if not changes:
        print("Nothing in this part.")
        return 0

    # If the PC goes down in the middle, a file stays changed. Then `git checkout` must be able to bring it back.
    files = sorted({change["file"] for change in changes})
    if subprocess.run(["git", "status", "--porcelain", "--", *files], cwd=root, capture_output=True, text=True).stdout:
        print("Commit first: these files have changes that could be lost.", *files, sep="\n  ")
        return 2
    began = time.monotonic()
    said = run(UNCHANGED)
    took = time.monotonic() - began
    if judge(said) != (False, "NOT NOTICED"):
        print("The tests do not pass even without a change:", said, sep="\n")
        return 2

    limit = max(AT_LEAST, 3 * took)
    print(f"Without a change the tests take {took:.0f} seconds. With one they get {limit:.0f}.\n")
    print(f"| Taken out ({options.list.stem}) | Noticed by |\n|---|---|", flush=True)
    missed = 0
    for change in changes:
        noticed, by = try_one(change, root, run, limit, the_list.get("does_not_count", ()))
        missed += not noticed
        cells = [cell.replace("|", "\\|") for cell in (change["name"], by if noticed else f"**{by}**")]
        print(f"| {cells[0]} | {cells[1]} |", flush=True)
    print(f"\n{len(changes) - missed} of {len(changes)} noticed.")
    return 1 if missed else 0


if __name__ == "__main__":
    sys.exit(main())
