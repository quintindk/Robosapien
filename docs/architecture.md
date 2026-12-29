# Architecture

## Goal

Modernise a stock WowWee Robosapien v1 without modifying its mechanical kinematics or replacing its motor control board. An older Android smartphone provides compute, vision, audio, and network connectivity, while a small ESP32 microcontroller bridges Bluetooth Low Energy (BLE) commands onto the Robosapien's internal `IR-OUT` signal line and monitors power and docking state.

## System Block Diagram

```text
                        ┌──────────────────────────────────────────────┐
                        │           Samsung Galaxy A53 5G              │
                        │                 ("Brain")                    │
                        │  - Camera (64 MP main + 12 MP 123° UW + 32MP)│
                        │  - Mic & stereo speakers (STT / TTS)         │
                        │  - Wi-Fi / 5G + IMU (accel, gyro, compass)   │
                        │  - Local API, vision docking, AI/play logic  │
                        └──────────────┬─────────────────▲─────────────┘
                                       │ BLE GATT        │ USB-C (5 V / 25 W max)
                                       │ (Control +      │ Charging only
                                       │  Telemetry)     │
                        ┌──────────────▼─────────────────┴─────────────┐
                        │              ESP32-C3 / ESP32-S3             │
                        │                 ("Bridge")                   │
                        │  - RMT hardware baseband TX (833 µs pulses)  │
                        │  - Battery rail ADC + dock contact sense     │
                        │  - Watchdog / keep-alive / power telemetry   │
                        └──────────────┬─────────────────▲─────────────┘
                                       │ Direct wire tap │ Power & sense
                                       │ IR-OUT (3.3 V)  │
                   ┌───────────────────▼──────┐   ┌──────┴────────────────────┐
                   │ Robosapien v1 Main Board │   │  Foot Power & Ballast     │
                   │  - Stock MCU & H-bridges │◄──┤  - 6 V rail (motors)      │
                   │  - 7 DC motors           │   │  - 5 V rail (phone + MCU) │
                   │  - Foot/hand/sonic inputs│   │  - Dock charging contacts │
                   └──────────────────────────┘   └───────────────────────────┘
```

## Subsystem Responsibilities

| Subsystem | Path | Responsibility |
|---|---|---|
| Protocol | `protocol/` | Single source of truth (`commands.json`) for v1 IR hex codes and timing |
| ESP32 Bridge | `bridge/esp32/` | BLE GATT server, jitter-free RMT baseband IR output, battery/dock telemetry |
| Legacy Pi Bridge | `bridge/pi-legacy/` | Cleaned-up Flask + `pigpio` bench fallback from 2022 |
| Android Brain | `brain/` | Vision (AprilTag docking, perception), audio (STT/TTS), high-level API and behaviours |
| 3D Models & CAD | `model/` | Caliper measurements, reference meshes, phone mount, battery tray, and dock CAD |
| Hardware Docs | `docs/hardware/`, `hardware/` | Wiring diagrams, BOM, power/ballast budget, and dock electrical spec |

## Architecture Decision Records

### ADR-001: ESP32 over BLE instead of Raspberry Pi Zero W or USB-OTG

- **Decision**: Replace the Raspberry Pi Zero W with an ESP32 (ESP32-C3 or ESP32-S3) communicating with the Android phone over BLE GATT.
- **Why**:
  - The Android phone already provides Linux-grade compute, Wi-Fi, camera, speakers, and microphones. Keeping a Pi Zero W adds weight, boot latency, and idle drain for no gain.
  - The Samsung Galaxy A53 5G has **no wireless (Qi) charging**. Using USB-OTG to talk to a microcontroller would fight with USB-C charging during auto-docking, as simultaneous OTG host mode and charging is unreliable on Android.
  - BLE leaves the phone's USB-C port dedicated to charging.
  - ESP32 includes a hardware RMT (Remote Control Transceiver) peripheral for microsecond-accurate baseband pulses, plus ADC pins for battery voltage and dock contact detection.

### ADR-002: Samsung Galaxy A53 5G as the Brain

- **Decision**: Standardise on the Samsung Galaxy A53 5G (`159.6 × 74.8 × 8.1 mm`, `189 g`, `5000 mAh`, Bluetooth 5.1, dual-band Wi-Fi, Exynos 1280, 123° ultra-wide rear camera, stereo speakers).
- **Note**: Verify the exact physical handset model number (SM-A536x vs a newer 2025 A5x model) and caliper measurements before printing final mounting brackets.
- **Software stack**: Prototype in **Termux + Termux:API** (Python, OpenCV, BLE/HTTP) for fast iteration over SSH, with the option to move hot-path camera/BLE handling into a lightweight Kotlin service if needed.

### ADR-003: Retain Stock Kinematics and Direct IR Wire Tap

- **Decision**: Keep the WowWee main board, 7 DC motors, H-bridges, and limit switches untouched. Inject commands directly into the `IR-OUT` pin on the main PCB.
- **Why**: Replacing the stock board requires driving 7 motors across 4 H-bridges plus reading all joint and bumper switches. Direct wire tap preserves every stock gait, demo, and safety limit while giving clean programmatic control.

### ADR-004: Foot Mass Must Be Preserved When Replacing D-Cells

- **Decision**: Maintain counterweight mass in the feet when replacing the 4× D-cell batteries, and avoid consumer USB power banks that brown out on pass-through charging or shut off under low idle load.
- **Why**: The Robosapien v1's open-loop bipedal gait relies on low centre of gravity from the foot batteries. Adding a `189 g` phone to the torso while removing ~550–600 g from the feet will make it unstable. See [docs/hardware/power-and-ballast.md](hardware/power-and-ballast.md).

### ADR-005: Headless Torso with 3D-Printed Portrait Screen-Forward Front Fascia

- **Decision**: Remove the stock head (and its unused IR receiver board) and replace the front torso chest panel with a custom 3D-printed structural fascia holding the Samsung Galaxy A53 5G in **portrait orientation with the 6.5" AMOLED screen and 32 MP front camera facing forward (`+Y`)**.
- **Why**:
  - Sheds top-heavy mass from the stock head and recesses the `189 g` handset closer to the torso's vertical centreline, cutting forward pitch torque during walking.
  - Eliminates vertical head-collar conflict with the `159.6 mm` phone and routes the bottom USB-C charge lead internally.
  - Unplugging the head IR receiver prevents `IR-OUT` contention with the ESP32-C3 SuperMini.
  - Turns the front fascia into an animated robot face and live telemetry display while keeping forward vision via the `32 MP` front camera.
- **Prerequisite**: Measure internal rear-shell screw bosses and shoulder gearbox clamping saddles with digital calipers after opening the torso clamshell before printing the full replacement fascia.
