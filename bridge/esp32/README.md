# ESP32 BLE Wire-Tap Bridge (`bridge/esp32`)

Target microcontroller bridge between the Samsung Galaxy A53 5G (BLE) and the Robosapien v1 internal `IR-OUT` baseband line.

## Target Hardware

- **Board**: ESP32-C3 SuperMini, Seeed XIAO ESP32-C3, or ESP32-S3 (native BLE 5.0 + hardware RMT peripheral + 12-bit ADC + 3.3 V GPIO).
- **Wiring**:
  - `GPIO_IR_OUT` -> `1 kΩ` series resistor -> Robosapien main board `IR-OUT`
  - `GND` -> Robosapien main board `GND`
  - `GPIO_VBAT_ADC` -> resistor divider from main battery pack (`6 V` / `2S` rail)
  - `GPIO_DOCK_SENSE` -> divider / optocoupler sensing dock contact input voltage

## Planned BLE GATT Contract

| Characteristic | Access | Payload | Purpose |
|---|---|---|---|
| `CMD_TX` | Write / Write Without Response | 1 byte (`0x80`–`0xFF`) or `[delay_10ms, code]...` | Transmit Robosapien v1 command(s) via RMT |
| `TELEMETRY` | Read / Notify | Packed struct or JSON: `vbat_mv`, `vdock_mv`, `docked`, `last_code`, `uptime_s` | Battery health, dock contact detection, diagnostics |
| `CONFIG` | Read / Write | Keep-alive interval (seconds), inter-command delay (ms) | Runtime tuning without reflashing |

## Baseband Transmitter Requirements

- Drive `GPIO_IR_OUT` using the ESP32 **RMT peripheral** at `1 µs` tick resolution so BLE radio interrupts never jitter the `833 µs` waveform.
- Follow the canonical timing in `protocol/commands.json`:
  - Idle HIGH (`1`)
  - Start LOW `8 × 833 µs` (`6664 µs`)
  - 8 bits MSB first: bit `1` = HIGH `3332 µs` / LOW `833 µs`, bit `0` = HIGH `833 µs` / LOW `833 µs`
  - Return HIGH and hold idle
- Enforce valid command range `0x80`–`0xFF` and serialize transmissions through a queue so concurrent BLE writes cannot corrupt an in-flight frame.

## Status

Design specification complete. Firmware scaffold (PlatformIO / ESP-IDF or Arduino-ESP32) is next in Phase 1 (`docs/roadmap.md`).
