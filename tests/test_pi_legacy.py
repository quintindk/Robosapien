"""Unit tests for the cleaned-up legacy Raspberry Pi bridge."""

from __future__ import annotations

import importlib.util
import sys
import unittest
from pathlib import Path

PI_LEGACY_DIR = Path(__file__).resolve().parents[1] / "bridge" / "pi-legacy"
if str(PI_LEGACY_DIR) not in sys.path:
    sys.path.insert(0, str(PI_LEGACY_DIR))

import robo

HAS_FLASK = importlib.util.find_spec("flask") is not None


class FakePi:
    """In-memory mock of pigpio.pi() for off-Pi testing."""

    def __init__(self, *, connected: bool = True) -> None:
        self.connected = connected
        self.modes: list[tuple[int, int]] = []
        self.writes: list[tuple[int, int]] = []
        self.waves_added: list[list[tuple[int, int, int]]] = []
        self.chains_sent: list[list[int]] = []
        self.clear_count = 0
        self.stopped = False
        self._next_wave_id = 0

    def set_mode(self, pin: int, mode: int) -> None:
        self.modes.append((pin, mode))

    def write(self, pin: int, level: int) -> None:
        self.writes.append((pin, level))

    def wave_clear(self) -> None:
        self.clear_count += 1

    def wave_add_generic(self, pulses: list[tuple[int, int, int]]) -> None:
        self.waves_added.append(pulses)

    def wave_create(self) -> int:
        wave_id = self._next_wave_id
        self._next_wave_id += 1
        return wave_id

    def wave_chain(self, wave: list[int]) -> None:
        self.chains_sent.append(list(wave))

    def wave_tx_busy(self) -> bool:
        return False

    def stop(self) -> None:
        self.stopped = True


class RoboDriverTests(unittest.TestCase):
    def test_disconnected_pigpio_raises(self) -> None:
        fake = FakePi(connected=False)
        with self.assertRaisesRegex(RuntimeError, "pigpiod"):
            robo.Robo(21, pi=fake)

    def test_create_code_encodes_msb_first(self) -> None:
        fake = FakePi()
        driver = robo.Robo(21, pi=fake)
        # 0x82 = 1000_0010 -> head, hi, lo, lo, lo, lo, lo, hi, lo, tail
        wave = driver.create_code(0x82)
        expected = [
            driver.wf_head,
            driver.wf_hi,
            driver.wf_lo,
            driver.wf_lo,
            driver.wf_lo,
            driver.wf_lo,
            driver.wf_lo,
            driver.wf_hi,
            driver.wf_lo,
            driver.wf_tail,
        ]
        self.assertEqual(wave, expected)

    def test_invalid_code_range_rejected(self) -> None:
        fake = FakePi()
        driver = robo.Robo(21, pi=fake)
        with self.assertRaises(ValueError):
            driver.create_code(0x7F)
        with self.assertRaises(ValueError):
            driver.create_code(0x100)

    def test_resolve_code_supports_names_aliases_hex_and_int(self) -> None:
        codes = robo.load_command_codes()
        self.assertEqual(robo.resolve_code("CONTROL_WakeUp", codes), 0xB1)
        self.assertEqual(robo.resolve_code("MOVE_RightHandStrike", codes), 0xC0)
        self.assertEqual(robo.resolve_code("0xCE", codes), 0xCE)
        self.assertEqual(robo.resolve_code(0x86, codes), 0x86)
        with self.assertRaises(KeyError):
            robo.resolve_code("NON_EXISTENT", codes)

    def test_send_code_and_cleanup(self) -> None:
        fake = FakePi()
        with robo.Robo(21, pi=fake) as driver:
            driver.send_code(0xB1, post_delay_s=0)
            self.assertEqual(len(fake.chains_sent), 1)
            self.assertEqual(fake.writes[-1], (21, 1))
        # Cleanup clears waves and is idempotent
        clear_after_exit = fake.clear_count
        driver.clean_up()
        self.assertEqual(fake.clear_count, clear_after_exit)
        with self.assertRaises(RuntimeError):
            driver.send_code(0xB1, post_delay_s=0)


@unittest.skipUnless(HAS_FLASK, "flask not installed in active interpreter")
class FlaskBridgeTests(unittest.TestCase):
    def setUp(self) -> None:
        import app as legacy_app

        self.created_drivers: list[robo.Robo] = []
        self.fake_pi = FakePi()

        def factory(pin: int) -> robo.Robo:
            driver = robo.Robo(pin, pi=self.fake_pi)
            original_send = driver.send_code

            def fast_send(code: int, *, post_delay_s: float = 0.0) -> None:
                original_send(code, post_delay_s=0.0)

            driver.send_code = fast_send  # type: ignore[method-assign]
            self.created_drivers.append(driver)
            return driver

        self.flask_app = legacy_app.create_app(gpio_pin=21, robo_factory=factory)
        self.client = self.flask_app.test_client()

    def tearDown(self) -> None:
        self.flask_app.extensions["robo_shutdown"]()

    def test_health_and_commands_return_json(self) -> None:
        resp = self.client.get("/")
        self.assertEqual(resp.status_code, 200)
        self.assertEqual(resp.content_type, "application/json")
        self.assertEqual(resp.get_json()["gpio_pin"], 21)

        cmds = self.client.get("/commands")
        self.assertEqual(cmds.status_code, 200)
        self.assertEqual(cmds.content_type, "application/json")
        self.assertEqual(cmds.get_json()["CONTROL_WakeUp"], "0xB1")

    def test_send_reuses_single_driver_instance(self) -> None:
        first = self.client.post("/send", json={"code": "CONTROL_WakeUp"})
        second = self.client.post("/send", data={"code_to_send": "PLAY_Roar"})
        self.assertEqual(first.status_code, 200)
        self.assertEqual(second.status_code, 200)
        self.assertEqual(first.get_json()["code"], "0xB1")
        self.assertEqual(second.get_json()["code"], "0xCE")
        self.assertEqual(len(self.created_drivers), 1)
        self.assertEqual(len(self.fake_pi.chains_sent), 2)

    def test_invalid_or_missing_command_returns_400_not_402(self) -> None:
        missing = self.client.post("/send", json={})
        self.assertEqual(missing.status_code, 400)

        unknown = self.client.post("/send", json={"code": "MOVE_Backflip"})
        self.assertEqual(unknown.status_code, 400)
        self.assertIn("error", unknown.get_json())

    def test_pigpiod_failure_returns_503(self) -> None:
        import app as legacy_app

        def broken_factory(pin: int) -> robo.Robo:
            return robo.Robo(pin, pi=FakePi(connected=False))

        broken_app = legacy_app.create_app(gpio_pin=21, robo_factory=broken_factory)
        resp = broken_app.test_client().post("/send", json={"code": "CONTROL_WakeUp"})
        self.assertEqual(resp.status_code, 503)


if __name__ == "__main__":
    unittest.main()
