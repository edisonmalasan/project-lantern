"""Checks how rules.py divides the tests: python tools/rules_test.py  (a second, no .NET)"""
import pathlib
import re
import tempfile
import unittest

import rules


def holds(which, name):
    """What `dotnet test --filter` does with the few signs that rules.py uses."""
    for one in which.split("&") if which else []:
        if one.startswith("("):
            if not any(each.split("~")[1] in name for each in one[1:-1].split("|")):
                return False
        elif re.fullmatch(r"FullyQualifiedName!~(.+)", one)[1] in name:
            return False
    return True


class Parts(unittest.TestCase):
    def test_every_test_is_in_exactly_one_part(self):
        names = rules.classes()
        self.assertGreater(len(names), 100)
        # Also one in a class that has no file of its own.
        tests = [f"Lantern.Tests.Rules.{name}.ATest" for name in names + ["NotInAnyFile"]]
        for parts in (1, 2, 3, rules.PARTS, 5):
            filters = [rules.part_filter(part, parts, names) for part in range(1, parts + 1)]
            for test in tests:
                self.assertEqual(1, sum(holds(one, test) for one in filters), f"{test} of {parts}")
            for one in filters:
                self.assertGreater(sum(holds(one, test) for test in tests), len(tests) // parts - 2)

    def test_what_runs_alone_is_in_no_part_and_is_there(self):
        source = "\n".join(file.read_text(encoding="utf-8") for file in (rules.ROOT / "game/Assets/Lantern/Tests/Rules").rglob("*Tests.cs"))
        for name in rules.ALONE:
            a_class, test = name.split(".")
            self.assertIn(f"class {a_class}", source)
            self.assertIn(f"void {test}(", source, "Has it another name now?")
            for part in range(1, rules.PARTS + 1):
                self.assertFalse(holds(rules.part_filter(part, rules.PARTS, rules.classes()), f"Lantern.Tests.Rules.{name}"))

    def test_a_name_within_another_is_not_taken_for_it(self):
        first, second = (rules.part_filter(part, 2, ["ChestTests", "BigChestTests"]) for part in (1, 2))
        self.assertFalse(holds(first, "Lantern.Tests.Rules.BigChestTests.ATest"))
        self.assertTrue(holds(second, "Lantern.Tests.Rules.BigChestTests.ATest"))

    def test_the_slowest_tests_and_classes_are_named(self):
        with tempfile.TemporaryDirectory() as folder:
            file = pathlib.Path(folder) / "1.trx"
            file.write_text(f'''<TestRun xmlns="{rules.SPACE[1:-1]}"><Results>
                <UnitTestResult testId="a" testName="Quick" duration="00:00:01.5000000" />
                <UnitTestResult testId="b" testName="Slow(1)" duration="00:01:02.0000000" /></Results><TestDefinitions>
                <UnitTest id="a"><TestMethod className="Lantern.Tests.Rules.BagTests" /></UnitTest>
                <UnitTest id="b"><TestMethod className="Lantern.Tests.Rules.BagTests, Lantern" /></UnitTest></TestDefinitions></TestRun>''')
            self.assertEqual(["  62.0 s  BagTests.Slow(1)", "  63.5 s  all of BagTests (part 1)"], rules.slowest([file], many=1))

    def test_the_slowest_classes_are_dealt_out_first(self):
        names = rules.classes()
        there = [name for name in rules.SLOW if name in names]
        self.assertGreaterEqual(len(there), rules.PARTS, "Do they have other names now?")
        self.assertEqual(there, names[:len(there)])


if __name__ == "__main__":
    unittest.main()
