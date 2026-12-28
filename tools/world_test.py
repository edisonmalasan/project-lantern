"""Checks what world.py says to what is typed, without making a World: python tools/world_test.py  (no .NET)"""
import contextlib
import io
import json
import pathlib
import subprocess
import sys
import unittest
from unittest import mock

sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent))
import world


class Worlds(unittest.TestCase):
    def say(self, *arguments):
        """Gives how it ended and what the maker was asked."""
        made = subprocess.CompletedProcess([], 0, stdout="E.E\n", stderr="")
        with mock.patch.object(world, "make", return_value=made) as make, mock.patch.object(sys, "argv", ["world.py", *arguments]):
            with contextlib.redirect_stdout(io.StringIO()), contextlib.redirect_stderr(io.StringIO()):
                try:
                    world.main()
                    return None, make.call_args
                except SystemExit as end:
                    return end.code, make.call_args

    def test_a_seed_of_nothing_or_of_spaces_gets_a_sentence(self):
        for seed in ("", "   "):
            end, asked = self.say(seed, "--text")
            self.assertEqual("That is no seed: type a number or any text.", end)
            self.assertIsNone(asked)

    def test_seed_ranges_reach_the_requested_measurement(self):
        for mode in ("check", "small", "larger"):
            end, asked = self.say("--" + mode, "1", "100")
            self.assertEqual(0, end)
            self.assertEqual((mode, "1", "100"), asked.args)

    def test_a_walker_who_cannot_return_fails_the_measurement(self):
        for which in ("walk_trap", "dig_trap"):
            answer = json.dumps({"seed": 1, "mirrored": False, "walk_trap": None, "dig_trap": None, which: "(20, 34)", "attempts": 1,
                                 "baseline": 1, "peak": 2, "extra": 1, "bytes": 1,
                                 "build_ms": 1, "walk_ms": 1, "dig_ms": 1, "total_ms": 3})
            with mock.patch.object(world.rules, "dotnet", return_value="fake"), mock.patch.object(subprocess, "run"), \
                    mock.patch.object(subprocess, "check_output", return_value=answer), contextlib.redirect_stdout(io.StringIO()):
                with self.assertRaisesRegex(ValueError, which):
                    world.small(1, 1, {})

    def test_both_walks_must_report(self):
        for missing in ("walk_trap", "dig_trap"):
            row = dict(seed=1, mirrored=False, walk_trap=None, dig_trap=None)
            del row[missing]
            with mock.patch.object(world.rules, "dotnet", return_value="fake"), mock.patch.object(subprocess, "run"), \
                    mock.patch.object(subprocess, "check_output", return_value=json.dumps(row)), contextlib.redirect_stdout(io.StringIO()):
                with self.assertRaisesRegex(KeyError, missing):
                    world.small(1, 1, {})

    def test_both_sides_and_only_over_budget_worlds_again_alone(self):
        for field, limit in (("total_ms", 5000), ("extra", 300_000_000)):
            for still_over in (False, True):
                calls = []

                def answer(command, **settings):
                    seed, mirrored = int(command[-2]), command[-1] == "True"
                    pair = seed, mirrored
                    first = pair not in calls
                    calls.append(pair)
                    row = dict(seed=seed, mirrored=mirrored, attempts=1, plans=1, baseline=1, peak=2, extra=1, bytes=1,
                               walk_trap=None, dig_trap=None, build_ms=1, walk_ms=1, dig_ms=1, total_ms=3)
                    row[field] = limit + int(pair == (2, True) and (first or still_over))
                    return json.dumps(row)

                with mock.patch.object(world.rules, "dotnet", return_value="fake"), mock.patch.object(subprocess, "run"), \
                        mock.patch.object(subprocess, "check_output", side_effect=answer), contextlib.redirect_stdout(io.StringIO()):
                    result = world.small(1, 2, {})
                self.assertCountEqual([(1, False), (1, True), (2, False), (2, True)], calls[:4])
                self.assertEqual([(2, True)], calls[4:])
                self.assertEqual(int(still_over), result.returncode)

    def test_only_attempts_that_had_a_plan_count_towards_95_percent(self):
        for extra, exit_code in ((2, 0), (3, 1)):
            def answer(command, **settings):
                seed, mirrored = int(command[-2]), command[-1] == "True"
                plans = 1 + (extra if (seed, mirrored) == (1, True) else 0)
                return json.dumps(dict(seed=seed, mirrored=mirrored, attempts=plans + 2, plans=plans,
                                       baseline=1, peak=2, extra=1, bytes=1, walk_trap=None, dig_trap=None, build_ms=1, walk_ms=1, dig_ms=1, total_ms=3))

            with mock.patch.object(world.rules, "dotnet", return_value="fake"), mock.patch.object(subprocess, "run"), \
                    mock.patch.object(subprocess, "check_output", side_effect=answer), \
                    contextlib.redirect_stdout(io.StringIO()), contextlib.redirect_stderr(io.StringIO()):
                # 38 successes from 40 Plans just pass. 38 from 41 do not.
                self.assertEqual(exit_code, world.small(1, 19, {}).returncode)

    def test_any_other_text_is_a_seed(self):
        for seed in ("7", " 7", "two words"):
            end, asked = self.say(seed, "--text")
            self.assertIsNone(end)
            self.assertEqual(("draw", seed), asked.args)


if __name__ == "__main__":
    unittest.main()
