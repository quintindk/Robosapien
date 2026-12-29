"""Legacy Raspberry Pi pigpio baseband IR driver for WowWee Robosapien v1.

Originally adapted from Carl Monk (@ForToffee) and AiboHack Robosapien IR codes.
"""

from __future__ import annotations

import json
import logging
import threading
import time
from pathlib import Path
from types import TracebackType
from typing import Any, Self

try:
    import pigpio
except ImportError:  # pragma: no cover - allows importing/testing off a Raspberry Pi
    pigpio = None

logger = logging.getLogger(__name__)

PROTOCOL_PATH = Path(__file__).resolve().parents[2] / "protocol" / "commands.json"
CYCLE_US = 833


def load_protocol(path: Path = PROTOCOL_PATH) -> dict[str, Any]:
    """Load the canonical Robosapien v1 protocol specification."""
    with path.open("r", encoding="utf-8") as handle:
        return json.load(handle)


def load_command_codes(path: Path = PROTOCOL_PATH) -> dict[str, int]:
    """Return a mapping of command names (including aliases) to integer codes."""
    protocol = load_protocol(path)
    codes = {
        name: int(meta["code"], 16)
        for name, meta in protocol["commands"].items()
    }
    for alias, target in protocol.get("aliases", {}).items():
        codes[alias] = codes[target]
    return codes


def resolve_code(command: str | int, command_codes: dict[str, int] | None = None) -> int:
    """Resolve a command name, hex string, or integer into a validated v1 IR code."""
    if isinstance(command, int) and not isinstance(command, bool):
        code = command
    elif isinstance(command, str):
        lookup = command_codes if command_codes is not None else load_command_codes()
        if command in lookup:
            code = lookup[command]
        elif command.lower().startswith("0x"):
            try:
                code = int(command, 16)
            except ValueError as exc:
                raise KeyError(f"Unknown Robosapien command: {command}") from exc
        else:
            raise KeyError(f"Unknown Robosapien command: {command}")
    else:
        raise TypeError(f"Unsupported command type: {type(command).__name__}")

    if not (0x80 <= code <= 0xFF):
        raise ValueError(f"Robosapien v1 code out of valid range 0x80-0xFF: 0x{code:02X}")
    return code


class Robo:
    """Direct baseband IR wire-tap driver using Raspberry Pi pigpio waveforms."""

    def __init__(
        self,
        pin: int = 21,
        *,
        pi: Any | None = None,
        pigpio_module: Any | None = None,
        cycle_us: int = CYCLE_US,
    ) -> None:
        self._pigpio = pigpio_module if pigpio_module is not None else pigpio
        if self._pigpio is None and pi is None:
            raise RuntimeError("pigpio is not installed; install it on a Raspberry Pi or pass a mock pi instance")

        self.pin = pin
        self.cycle_us = cycle_us
        self._lock = threading.Lock()
        self._closed = False
        self._owns_pi = pi is None

        self.pi = pi if pi is not None else self._pigpio.pi()
        if not getattr(self.pi, "connected", True):
            raise RuntimeError("Could not connect to pigpiod daemon (is 'sudo pigpiod' running?)")

        output_mode = getattr(self._pigpio, "OUTPUT", 1) if self._pigpio is not None else 1
        self.pi.set_mode(self.pin, output_mode)
        self.pi.write(self.pin, 1)
        self.pi.wave_clear()

        self.wf_head = self._add_wave(8, 8)
        self.wf_hi = self._add_wave(4, 1)
        self.wf_lo = self._add_wave(1, 1)
        self.wf_tail = self._add_wave(8, 8)

    def __enter__(self) -> Self:
        return self

    def __exit__(
        self,
        exc_type: type[BaseException] | None,
        exc_val: BaseException | None,
        exc_tb: TracebackType | None,
    ) -> None:
        self.clean_up()

    def _pulse(self, gpio_on: int, gpio_off: int, delay_us: int) -> Any:
        if self._pigpio is not None and hasattr(self._pigpio, "pulse"):
            return self._pigpio.pulse(gpio_on, gpio_off, delay_us)
        return (gpio_on, gpio_off, delay_us)

    def _add_wave(self, hi_cycles: int, lo_cycles: int) -> int:
        mask = 1 << self.pin
        self.pi.wave_add_generic(
            [
                self._pulse(mask, 0, hi_cycles * self.cycle_us),
                self._pulse(0, mask, lo_cycles * self.cycle_us),
            ]
        )
        return self.pi.wave_create()

    def create_code(self, code: int) -> list[int]:
        """Build the pigpio wave chain for an 8-bit MSB-first Robosapien command."""
        validated = resolve_code(code)
        data = validated
        wave = [self.wf_head]
        for _ in range(8):
            if data & 0x80:
                wave.append(self.wf_hi)
            else:
                wave.append(self.wf_lo)
            data = (data << 1) & 0xFF
        wave.append(self.wf_tail)
        logger.debug("Encoded command 0x%02X into wave chain %s", validated, wave)
        return wave

    def send_wave(self, wave: list[int]) -> None:
        """Transmit a prepared wave chain and return the line to idle HIGH."""
        if self._closed:
            raise RuntimeError("Robo driver has been cleaned up")
        self.pi.wave_chain(wave)
        while self.pi.wave_tx_busy():
            time.sleep(0.002)
        self.pi.write(self.pin, 1)

    def send_code(self, code: int, *, post_delay_s: float = 0.5) -> None:
        """Transmit a Robosapien command code safely under a lock."""
        wave = self.create_code(code)
        with self._lock:
            self.send_wave(wave)
            if post_delay_s > 0:
                time.sleep(post_delay_s)

    def clean_up(self) -> None:
        """Release pigpio waveform buffers and close the daemon connection."""
        with self._lock:
            if self._closed:
                return
            self._closed = True
            self.pi.wave_clear()
            if self._owns_pi:
                self.pi.stop()
