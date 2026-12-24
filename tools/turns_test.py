"""Checks that heavy runs take turns: python tools/turns_test.py  (starts no Unity and no .NET, takes about 10 seconds)"""
import contextlib
import io
import os
import pathlib
import subprocess
import sys
import tempfile
import time
import unittest

sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent))
import turns

HOLD = """
import sys, time; sys.path.insert(0, sys.argv[1]); import turns
turns.REST = turns.LONG_REST = 0
with turns.mine(sys.argv[3], folder=sys.argv[2]):
    print("in", time.time(), flush=True); time.sleep(float(sys.argv[4])); print("out", time.time(), flush=True)
"""


class Turns(unittest.TestCase):
    def setUp(self):
        folder = tempfile.TemporaryDirectory(ignore_cleanup_errors=True)
        self.addCleanup(folder.cleanup)
        self.folder = pathlib.Path(folder.name)

    def start(self, what, seconds):
        run = subprocess.Popen([sys.executable, "-c", HOLD, str(pathlib.Path(turns.__file__).parent), str(self.folder),
                                what, str(seconds)], stdout=subprocess.PIPE, text=True)
        self.addCleanup(run.stdout.close)
        self.addCleanup(run.wait)
        self.addCleanup(run.kill)
        return run

    def take(self):
        """Takes a turn here, without resting, and gives what was said."""
        said = io.StringIO()
        with unittest.mock.patch.multiple(turns, REST=0, LONG_REST=0, MAX_WAIT=8), contextlib.redirect_stdout(said):
            with turns.mine("me", folder=self.folder):
                pass
        return said.getvalue()

    def test_two_runs_are_never_at_once(self):
        runs = [self.start(f"run {i}", 0.4) for i in range(3)]
        times = []
        for run in runs:
            lines = [line.split() for line in run.communicate(timeout=20)[0].splitlines()]
            times.append([float(line[1]) for line in lines if line[0] in ("in", "out")])
        times.sort()
        for (_, out), (into, _) in zip(times, times[1:]):
            self.assertLessEqual(out, into)

    def test_it_says_for_whom_it_waits(self):
        self.start("the bag tests", 1.5).stdout.readline()
        self.assertIn("the bag tests", self.take())

    def test_a_killed_run_blocks_nobody(self):
        run = self.start("killed", 60)
        run.stdout.readline()
        run.kill()
        run.wait()
        self.assertNotIn("killed", self.take())

    def test_what_a_power_cut_leaves_blocks_nobody(self):
        (self.folder / turns.QUEUE).mkdir()
        (self.folder / turns.QUEUE / f"{1:020d}-1234").touch()
        for name in (turns.LOCK, turns.HOLDER, turns.HISTORY):
            (self.folder / name).write_bytes(bytes(300))
        self.assertEqual("", self.take())

    def test_a_waiting_run_is_not_mistaken_for_a_leftover(self):
        with turns.place_in_queue(self.folder) as first:
            self.assertEqual([first], turns.waiting(self.folder))
            self.assertEqual([first], turns.waiting(self.folder))

    def test_a_run_waits_after_the_last_one(self):
        ended = 1000.0
        self.assertEqual(0, turns.rest([], ended))
        self.assertEqual(turns.REST, turns.rest([[900, ended]], ended))
        self.assertEqual(turns.REST - 5, turns.rest([[900, ended]], ended + 5))
        self.assertEqual(0, turns.rest([[900, ended]], ended + turns.REST))

    def test_after_five_quick_runs_the_rest_is_longer(self):
        quick = [[i * 30, i * 30 + 10] for i in range(5)]
        self.assertEqual(turns.REST, turns.rest(quick[1:], 130))
        self.assertEqual(turns.LONG_REST, turns.rest(quick, 130))
        self.assertEqual(0, turns.rest(quick, 130 + turns.LONG_REST))
        after_a_long_rest = quick + [[130 + turns.LONG_REST, 210]]
        self.assertEqual(turns.REST, turns.rest(after_a_long_rest, 210), "The count begins again.")

    def test_a_clock_that_was_set_back_does_not_block(self):
        self.assertEqual(0, turns.rest([[9000, 9010]], 1000))

    def test_the_rest_is_really_taken(self):
        said = io.StringIO()
        with unittest.mock.patch.multiple(turns, REST=1, LONG_REST=1), contextlib.redirect_stdout(said):
            with turns.mine("first", folder=self.folder):
                pass
            ended = time.monotonic()
            with turns.mine("second", folder=self.folder):
                self.assertGreaterEqual(time.monotonic() - ended, 0.9)
        self.assertIn("rest", said.getvalue())

    def test_a_run_that_was_killed_counts_as_a_run(self):
        run = self.start("killed", 60)
        run.stdout.readline()
        run.kill()
        run.wait()
        self.assertEqual(1, len(turns.history(self.folder)))


import unittest.mock  # noqa: E402  (used inside the tests)

if __name__ == "__main__":
    unittest.main()
