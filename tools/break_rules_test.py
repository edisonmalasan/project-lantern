"""Checks break_rules.py with pretended test runs: python tools/break_rules_test.py  (a second, no .NET)"""
import contextlib
import io
import pathlib
import subprocess
import sys
import tempfile
import unittest
import unittest.mock

sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent))
import break_rules

PASSED = "Passed!  - Failed:     0, Passed:     9\nexit 0"
FAILED = "  Failed SortingWorks [3 ms]\n  Failed Refused(1,\"a [b]\") [1 ms]\n  Failed Refused(2) [< 1 ms]\nFailed!  - Failed: 3\nexit 1"
ENDLESS = break_rules.rules.BEGIN + break_rules.STOPPED


class Breaks(unittest.TestCase):
    def setUp(self):
        folder = tempfile.TemporaryDirectory(ignore_cleanup_errors=True)
        self.addCleanup(folder.cleanup)
        self.root = pathlib.Path(folder.name)
        self.rule = self.root / "Rule.cs"
        tests = self.root / break_rules.TESTS
        tests.mkdir(parents=True)
        (tests / "Tests.cs").write_text("[Test] public void SortingWorks() { }\n// Not a test: SortingWork", encoding="utf-8")
        self.rule.write_bytes("if (count < 1)\r\n    return;\r\nif (full)\r\n    return;\r\n".encode())
        subprocess.run("git init -q . && git add Rule.cs && git -c user.name=t -c user.email=t commit -qm t", shell=True,
                       cwd=self.root, check=True)

    def run_list(self, *changes, answers=(FAILED,), part="1/1", first=PASSED, top=""):
        """Gives the exit code, what was printed and what the file held during each run."""
        path = self.root / "list.toml"
        path.write_text(top + "\n".join(f"[[break]]\nname = \"{n}\"\nfile = \"Rule.cs\"\nold = '''{a}'''\nnew = '''{b}'''"
                                  for n, a, b in changes), encoding="utf-8")
        left, held, self.limits = [first, *answers], [], []

        def run(limit):
            self.limits.append(limit)
            held.append(self.rule.read_bytes().decode())
            return left.pop(0)
        said, before = io.StringIO(), self.rule.read_bytes()
        with contextlib.redirect_stdout(said):
            code = break_rules.main([str(path), "--part", part], root=self.root, run=run)
        self.assertEqual(before, self.rule.read_bytes(), "Put back.")
        return code, said.getvalue(), held

    def test_a_change_that_a_test_notices(self):
        code, said, held = self.run_list(("at least one", "count < 1", "false"))
        self.assertEqual(0, code)
        self.assertIn("| at least one | SortingWorks, Refused |", said)
        self.assertIn("if (false)\r\n", held[1])

    def test_a_change_over_two_lines(self):
        code, _, held = self.run_list(("full", "if (full)\n    return;", ""))
        self.assertEqual(0, code)
        self.assertNotIn("full", held[1])

    def test_what_is_not_noticed_fails(self):
        code, said, _ = self.run_list(("a", "count < 1", "false"), ("b", "full", "true"), answers=(PASSED, FAILED))
        self.assertEqual(1, code)
        self.assertIn("| a | **NOT NOTICED** |", said)
        self.assertIn("1 of 2 noticed", said)

    def test_a_test_that_does_not_count_notices_nothing(self):
        only = "  Failed SortingWorks(1) [3 ms]\nFailed!  - Failed: 1\nexit 1"
        code, said, _ = self.run_list(("a", "count < 1", "false"), ("b", "full", "true"), answers=(only, FAILED),
                                      top='does_not_count = ["SortingWorks"]\n')
        self.assertEqual(1, code)
        self.assertIn("| a | **NOT NOTICED, only by SortingWorks** |", said)
        self.assertIn("| b | Refused |", said)

    def test_a_name_that_is_no_test_is_an_error(self):
        code, said, held = self.run_list(("a", "count < 1", "false"), top='does_not_count = ["SortingWorks", "SortingWork"]\n')
        self.assertEqual(2, code)
        self.assertEqual("does_not_count names no test: SortingWork\n", said)
        self.assertEqual([], held, "Nothing was run.")

    def test_a_change_that_cannot_be_judged_fails(self):
        for text, answer in [("DOES NOT COMPILE", "Bag.cs(3,1): error CS0103: no such name [x]\nexit 1"),
                             ("NO RESULT", "No .NET kit\nexit 1"), ("NO RESULT", "Passed!  - Failed: 0\nexit 1")]:
            code, said, _ = self.run_list(("a", "count < 1", "x"), answers=(answer,))
            self.assertEqual(1, code)
            self.assertIn(text, said)

    def test_the_old_text_must_be_there_exactly_once(self):
        for old, times in [("return;", 2), ("nowhere", 0)]:
            code, said, held = self.run_list(("a", old, "x"))
            self.assertEqual((1, 1), (code, len(held)))
            self.assertIn(f"FOUND {times} TIMES", said)
        self.assertEqual(1, self.run_list(("a", "full", "full"))[0])

    def test_a_run_that_crashes_or_never_ends_is_noticed(self):
        self.assertEqual(0, self.run_list(("a", "full", "x"), answers=(ENDLESS,))[0])
        self.assertEqual(0, self.run_list(("a", "full", "x"), answers=("Test host process crashed : Stack overflow.\nexit 1",))[0])

    def test_what_failed_before_a_run_was_stopped_is_named(self):
        some = break_rules.rules.BEGIN + "\n  Failed SortingWorks [3 ms]" + break_rules.STOPPED
        self.assertIn("| a | SortingWorks |", self.run_list(("a", "full", "x"), answers=(some,))[1])
        said = self.run_list(("a", "full", "x"), answers=(some,), top='does_not_count = ["SortingWorks"]\n')[1]
        self.assertIn("| a | the tests never end |", said)

    def test_a_run_that_was_stopped_before_its_tests_began_shows_nothing(self):
        code, said, _ = self.run_list(("a", "full", "x"), answers=("Waiting for: another agent" + break_rules.STOPPED,))
        self.assertEqual(1, code)
        self.assertIn("| a | **NO RESULT: Waiting for: another agent", said)

    def test_with_a_change_they_get_three_times_as_long_as_without(self):
        for took, limit in (10, 480), (400, 1200):
            with unittest.mock.patch("break_rules.time.monotonic", side_effect=[1000, 1000 + took]):
                self.run_list(("a", "full", "x"))
            self.assertEqual([break_rules.UNCHANGED, limit], self.limits)

    def test_tests_that_take_too_long_without_a_change_are_no_ground_to_count_on(self):
        code, _, held = self.run_list(("a", "full", "x"), first=ENDLESS)
        self.assertEqual((2, 1), (code, len(held)))

    def test_nothing_is_tried_if_the_tests_fail_already(self):
        code, _, held = self.run_list(("a", "full", "x"), first=FAILED)
        self.assertEqual((2, 1), (code, len(held)))

    def test_nothing_is_tried_on_a_file_with_changes(self):
        self.rule.write_bytes(self.rule.read_bytes() + b"// mine")
        code, _, held = self.run_list(("a", "full", "x"))
        self.assertEqual((2, 0), (code, len(held)))

    def test_the_parts_together_are_the_whole_list(self):
        changes = [(name, "full", name) for name in "abcde"]
        said = [self.run_list(*changes, part=f"{part}/3", answers=(FAILED,) * 5)[1] for part in (1, 2, 3)]
        for name, *_ in changes:
            self.assertEqual(1, sum(f"| {name} |" in one for one in said), name)
        self.assertEqual(0, self.run_list(("a", "full", "x"), part="2/3")[0], "An empty part is no fault.")

    def test_a_look_at_all_lists_names_each_change_that_lost_its_text(self):
        lists = self.root / break_rules.LISTS
        lists.mkdir(parents=True)

        def look(*olds):
            for i, (old, new, file) in enumerate(olds):
                (lists / f"{i}.toml").write_text(f"[[break]]\nname = 'n{i}'\nfile = '{file}'\nold = '''{old}'''\nnew = '{new}'", encoding="utf-8")
            said = io.StringIO()
            with contextlib.redirect_stdout(said):
                return break_rules.main(["--fits"], root=self.root, run=None), said.getvalue()
        self.assertEqual(1, look()[0], "No list at all is a wrong place.")
        self.assertEqual((0, "1 of 1 changes in 1 lists find their text.\n"), look(("if (full)\n    return;", "", "Rule.cs")))
        code, said = look(("full", "x", "Rule.cs"), ("return;", "x", "Rule.cs"), ("full", "full", "Rule.cs"), ("full", "x", "No.cs"))
        self.assertEqual(1, code)
        for line in ("1: n1: OLD TEXT FOUND 2 TIMES in Rule.cs", "2: n2: CHANGES NOTHING", "3: n3: NO SUCH FILE", "1 of 4 changes"):
            self.assertIn(line, said)
        self.assertNotIn("n0", said)


if __name__ == "__main__":
    unittest.main()
