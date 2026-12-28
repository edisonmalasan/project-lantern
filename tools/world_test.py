"""Checks what world.py says to what is typed, without making a World: python tools/world_test.py  (no .NET)"""
import contextlib
import io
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

    def test_any_other_text_is_a_seed(self):
        for seed in ("7", " 7", "two words"):
            end, asked = self.say(seed, "--text")
            self.assertIsNone(end)
            self.assertEqual(("draw", seed), asked.args)


if __name__ == "__main__":
    unittest.main()
