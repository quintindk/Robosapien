"""Validation tests for protocol/commands.json."""

from __future__ import annotations

import json
import unittest
from pathlib import Path

PROTOCOL_PATH = Path(__file__).resolve().parents[1] / "protocol" / "commands.json"


class ProtocolTests(unittest.TestCase):
    def setUp(self) -> None:
        with PROTOCOL_PATH.open("r", encoding="utf-8") as handle:
            self.protocol = json.load(handle)

    def test_timing_matches_v1_spec(self) -> None:
        timing = self.protocol["timing"]
        self.assertEqual(timing["clock_hz"], 1200)
        self.assertEqual(timing["cycle_us"], 833)
        self.assertEqual(timing["idle_level"], 1)
        self.assertEqual(timing["start_low_cycles"], 8)
        self.assertEqual(timing["bit_0"], {"high_cycles": 1, "low_cycles": 1})
        self.assertEqual(timing["bit_1"], {"high_cycles": 4, "low_cycles": 1})
        self.assertEqual(timing["bit_order"], "msb_first")
        self.assertEqual(timing["bits"], 8)

    def test_commands_are_unique_and_within_v1_range(self) -> None:
        commands = self.protocol["commands"]
        self.assertGreaterEqual(len(commands), 60)

        seen_codes: dict[int, str] = {}
        valid_categories = {"control", "movement", "play", "programming"}
        valid_shifts = {"none", "green", "orange", "undocumented"}

        for name, entry in commands.items():
            code_str = entry["code"]
            self.assertRegex(code_str, r"^0x[0-9A-F]{2}$", f"Invalid hex format for {name}")
            code = int(code_str, 16)
            self.assertGreaterEqual(code, 0x80, f"{name} must have MSB set")
            self.assertLessEqual(code, 0xFF, f"{name} exceeds 8-bit range")
            self.assertNotIn(code, seen_codes, f"Duplicate hex {code_str} for {name} and {seen_codes.get(code)}")
            seen_codes[code] = name
            self.assertIn(entry["category"], valid_categories)
            self.assertIn(entry["shift"], valid_shifts)
            self.assertTrue(entry["description"].strip())

    def test_aliases_resolve_to_existing_commands(self) -> None:
        commands = self.protocol["commands"]
        for alias, target in self.protocol.get("aliases", {}).items():
            self.assertNotIn(alias, commands, f"Alias {alias} duplicates primary command name")
            self.assertIn(target, commands, f"Alias {alias} targets unknown command {target}")

    def test_key_verified_codes(self) -> None:
        commands = self.protocol["commands"]
        self.assertEqual(commands["MOVE_TurnRight"]["code"], "0x80")
        self.assertEqual(commands["MOVE_RightArmOut"]["code"], "0x82")
        self.assertEqual(commands["MOVE_Stop"]["code"], "0x8E")
        self.assertEqual(commands["CONTROL_WakeUp"]["code"], "0xB1")
        self.assertEqual(commands["MOVE_High5"]["code"], "0xC4")
        self.assertEqual(commands["PLAY_Roar"]["code"], "0xCE")
        self.assertEqual(commands["CONTROL_PowerOff"]["code"], "0xD1")
        self.assertEqual(commands["CONTROL_NoOp"]["code"], "0xEF")


if __name__ == "__main__":
    unittest.main()
