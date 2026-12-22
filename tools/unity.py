"""Runs Unity one job at a time across all worktrees, because the PC has 8 GB of memory.

  python tools/unity.py                 runs all tests and prints a short summary
  python tools/unity.py run ./game ...  runs any other `unity` command
The full output goes to game/Logs/unity-cli.log.
"""
import contextlib
import msvcrt
import os
import pathlib
import re
import subprocess
import sys
import tempfile
import time
import xml.etree.ElementTree as ET

ROOT = pathlib.Path(__file__).resolve().parent.parent
RESULTS = ROOT / "game/TestResults/playmode.xml"
LOG = ROOT / "game/Logs/unity-cli.log"
LOCK = pathlib.Path(tempfile.gettempdir()) / "project-lantern-unity.lock"
QUEUE = pathlib.Path(tempfile.gettempdir()) / "project-lantern-unity-queue"
MAX_WAIT_SECONDS = 60 * 60
TEST_ARGS = ["test", "./game", "--mode", "PlayMode", "--output", str(RESULTS),
             "--timeout", "1800", "--non-interactive", "--", "-nographics"]


@contextlib.contextmanager
def place_in_queue():
    """An open file per waiting run, named by arrival time. Windows deletes it even if the run crashes."""
    QUEUE.mkdir(exist_ok=True)
    ticket = QUEUE / f"{time.time_ns():020d}-{os.getpid()}"
    handle = os.open(ticket, os.O_CREAT | os.O_EXCL | os.O_RDWR | os.O_TEMPORARY)
    try:
        yield ticket.name
    finally:
        os.close(handle)


def take_turn(lock, ticket):
    """First come, first served. Windows releases the lock by itself if the holder crashes."""
    deadline = time.monotonic() + MAX_WAIT_SECONDS
    told = False
    while True:
        if min(os.listdir(QUEUE), default=ticket) >= ticket:
            with contextlib.suppress(OSError):
                lock.seek(0)
                msvcrt.locking(lock.fileno(), msvcrt.LK_NBLCK, 1)
                return
        if time.monotonic() > deadline:
            sys.exit("Gave up after waiting 60 minutes for Unity.")
        if not told:
            print("Waiting for another agent to finish with Unity...", flush=True)
            told = True
        time.sleep(1)


def editor_is_open():
    listing = subprocess.run(["tasklist", "/FI", "IMAGENAME eq Unity.exe", "/FO", "CSV", "/NH"],
                             capture_output=True, text=True).stdout
    # The command-line tool is also called unity.exe; the Editor has a capital U.
    return '"Unity.exe"' in listing


def print_test_summary():
    log = LOG.read_text(encoding="utf-8", errors="replace")
    for line in sorted({l.strip() for l in log.splitlines() if re.search(r"error CS\d+", l)})[:20]:
        print(line)
    if not RESULTS.exists():
        print("No test results were written.")
        return
    run = ET.parse(RESULTS).getroot()
    for case in run.iter("test-case"):
        if case.get("result") == "Failed":
            print(f"FAILED {case.get('name')}: {(case.findtext('.//message') or '').strip()}")
    print(f"{run.get('result')}: {run.get('passed')} of {run.get('total')} passed, {run.get('failed')} failed")


def main():
    args = sys.argv[1:]
    is_test = not args
    LOG.parent.mkdir(parents=True, exist_ok=True)
    with open(LOCK, "a+b") as lock:
        with place_in_queue() as ticket:
            take_turn(lock, ticket)
        if editor_is_open():
            sys.exit("Unity is already open. Close it first.")
        if is_test:
            RESULTS.unlink(missing_ok=True)
        with open(LOG, "wb") as log:
            code = subprocess.run(["unity", *(args or TEST_ARGS)], cwd=ROOT, stdin=subprocess.DEVNULL,
                                  stdout=log, stderr=subprocess.STDOUT).returncode
    if is_test:
        print_test_summary()
    else:
        print("\n".join(LOG.read_text(encoding="utf-8", errors="replace").splitlines()[-15:]))
    print(f"exit {code} (full output: {LOG})")
    return code


if __name__ == "__main__":
    sys.exit(main())
