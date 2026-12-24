"""One heavy run at a time on this PC, over all worktrees, with a rest in between.

    with turns.mine("tests of the rules"):
        ...

Used by unity.py and rules.py. First come, first served. Decision 42 in docs/decisions.md says why.
"""
import contextlib
import json
import os
import pathlib
import sys
import tempfile
import time

try:
    import msvcrt
except ImportError:
    msvcrt = None  # Not Windows: a build machine, which has nobody to take turns with.

REST = 15        # seconds between two runs
LONG_REST = 60   # after so many runs in a row, each less than this after the one before
IN_A_ROW = 5
MAX_WAIT = 60 * 60

LOCK = "project-lantern-unity.lock"
QUEUE = "project-lantern-unity-queue"
HOLDER = "project-lantern-turn.txt"
HISTORY = "project-lantern-turns.json"


@contextlib.contextmanager
def mine(what, folder=tempfile.gettempdir()):
    if msvcrt is None:
        yield
        return
    folder = pathlib.Path(folder)
    with open(folder / LOCK, "a+b") as lock:
        with place_in_queue(folder) as ticket:
            wait_for_the_lock(lock, ticket, folder)
        (folder / HOLDER).write_text(f"{what}, in {pathlib.Path.cwd()}, since {time.strftime('%H:%M:%S')}", encoding="utf-8")
        runs = history(folder)
        seconds = rest(runs, time.time())
        if seconds > 0:
            print(f"Letting the PC rest for {seconds:.0f} seconds before this run...", flush=True)
            time.sleep(seconds)
        # Written at the start too, so that a run that is killed or takes the PC down counts.
        this = [time.time(), time.time()]
        runs = (runs + [this])[-IN_A_ROW:]
        remember(folder, runs)
        try:
            yield
        finally:
            this[1] = time.time()
            remember(folder, runs)


def rest(runs, now):
    """How many seconds the next run must wait. Runs are [start, end], oldest first."""
    runs = [run for run in runs if run[1] <= now]  # A clock that was set back must not block anybody.
    if not runs:
        return 0
    row = 1
    while row < len(runs) and runs[-row][0] - runs[-row - 1][1] < LONG_REST:
        row += 1
    return max(0, runs[-1][1] + (LONG_REST if row >= IN_A_ROW else REST) - now)


def history(folder):
    """The last runs. An unreadable file, as after a crash of the PC, counts as none."""
    try:
        return [[float(start), float(end)] for start, end in json.loads((folder / HISTORY).read_text())]
    except (OSError, ValueError, TypeError):
        return []


def remember(folder, runs):
    (folder / HISTORY).write_text(json.dumps(runs))


@contextlib.contextmanager
def place_in_queue(folder):
    """An open file per waiting run, named by arrival time. Windows deletes it even if the run crashes."""
    queue = folder / QUEUE
    queue.mkdir(exist_ok=True)
    ticket = queue / f"{time.time_ns():020d}-{os.getpid()}"
    handle = os.open(ticket, os.O_CREAT | os.O_EXCL | os.O_RDWR | os.O_TEMPORARY)
    try:
        yield ticket.name
    finally:
        os.close(handle)


def waiting(folder):
    """The tickets of runs that really wait. If the PC itself went down, Windows had no time to delete the others."""
    tickets = []
    for name in sorted(os.listdir(folder / QUEUE)):
        try:
            open(folder / QUEUE / name, "rb").close()
        except PermissionError:
            tickets.append(name)  # Its run has it open.
        except FileNotFoundError:
            pass
        else:
            (folder / QUEUE / name).unlink(missing_ok=True)
    return tickets


def wait_for_the_lock(lock, ticket, folder):
    """Windows releases the lock by itself if the holder crashes."""
    deadline = time.monotonic() + MAX_WAIT
    told = None
    while True:
        before_me = [name for name in waiting(folder) if name < ticket]
        if not before_me:
            with contextlib.suppress(OSError):
                lock.seek(0)
                msvcrt.locking(lock.fileno(), msvcrt.LK_NBLCK, 1)
                return
        if time.monotonic() > deadline:
            sys.exit(f"Gave up after waiting {MAX_WAIT // 60} minutes for a turn.")
        try:
            holder = (folder / HOLDER).read_text(encoding="utf-8")
        except (OSError, ValueError):
            holder = "another run"
        if holder != told:
            print(f"Waiting for: {holder}. {len(before_me)} more before this one.", flush=True)
            told = holder
        time.sleep(0.5)
