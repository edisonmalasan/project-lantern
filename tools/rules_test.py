"""Checks how rules.py divides the tests: python tools/rules_test.py  (a second, no .NET)"""
import re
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
        for parts in (1, 2, 3, 5):
            filters = [rules.part_filter(part, parts, names) for part in range(1, parts + 1)]
            for test in tests:
                self.assertEqual(1, sum(holds(one, test) for one in filters), f"{test} of {parts}")
            for one in filters:
                self.assertGreater(sum(holds(one, test) for test in tests), len(tests) // parts - 2)

    def test_a_name_within_another_is_not_taken_for_it(self):
        first, second = (rules.part_filter(part, 2, ["ChestTests", "BigChestTests"]) for part in (1, 2))
        self.assertFalse(holds(first, "Lantern.Tests.Rules.BigChestTests.ATest"))
        self.assertTrue(holds(second, "Lantern.Tests.Rules.BigChestTests.ATest"))


if __name__ == "__main__":
    unittest.main()
