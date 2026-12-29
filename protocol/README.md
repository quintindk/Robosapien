# Robosapien v1 Protocol

`commands.json` is the single source of truth for Robosapien v1 IR command codes and baseband timing across every subsystem (`bridge/esp32`, `bridge/pi-legacy`, and `brain`).

## Baseband Signal Summary

When wired directly into the Robosapien main board `IR-OUT` pin (bypassing the 39.2 kHz optical carrier), commands are space-encoded active-low waveforms on a 1200 Hz bit clock (`1 cycle = 833 µs`):

- **Idle**: HIGH (`3.3 V`)
- **Start**: LOW for `8` cycles (`6664 µs`)
- **Data**: 8 bits, MSB first (MSB is always `1`, valid range `0x80`–`0xFF`)
  - Bit `0`: HIGH `1` cycle (`833 µs`), LOW `1` cycle (`833 µs`)
  - Bit `1`: HIGH `4` cycles (`3332 µs`), LOW `1` cycle (`833 µs`)
- **End**: Return HIGH and hold idle (no explicit stop bit)

See [docs/hardware/wire-tap.md](../docs/hardware/wire-tap.md) for wiring and logic-level details.

## Validation

Run the protocol schema and uniqueness checks:

```bash
python3 -m unittest tests/test_protocol.py
```
