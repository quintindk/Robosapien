# Roadmap

Phased plan to take the unboxed Robosapien v1 from a stock 2004 toy to an autonomous Android-brained, self-recharging robot without reworking its mechanical kinematics.

## Phase 0: Repo & Bench Baseline (Current)

- [x] Migrate repo to `main`, consolidate `protocol/commands.json`, clean up legacy Pi bridge
- [x] Research existing Robosapien 3D models and document findings in `model/README.md`
- [ ] Unbox inspection: verify stock Robosapien v1 walks, arms work, and all limit switches respond on fresh batteries
- [ ] Verify exact Samsung phone model number and OS version
- [ ] Record caliper measurements and mass baseline in `model/measurements.md`
- [ ] Measure idle and peak motor current draw on the bench

## Phase 1: ESP32 BLE Wire-Tap Bridge (`bridge/esp32`)

- [ ] Tap `IR-OUT` and `GND` with a 1 kΩ series resistor and verify 3.3 V idle logic level
- [ ] Implement ESP32 RMT baseband transmitter from `protocol/commands.json` timing (`833 µs` cycle)
- [ ] Expose BLE GATT service:
  - Command write characteristic (single byte `0x80`–`0xFF` or queued sequence)
  - Telemetry notify/read characteristic (battery voltage mV, dock sense boolean, uptime, last command status)
- [ ] Add keep-alive / watchdog behaviour and bench test from laptop and from the A53 over BLE

## Phase 2: Power & Foot Ballast Upgrade (`hardware/`, `model/`)

- [ ] Finalise battery pack topology (2S LiFePO4 / 2S Li-ion in feet + dual buck converters vs verified UPS pack)
- [ ] Design and 3D-print custom foot battery trays / covers (referencing `model/README.md` Printables foot cover)
- [ ] Validate walking stability with a `189 g` dummy weight mounted at the planned phone position
- [ ] Wire ESP32 ADC voltage divider and verify accurate telemetry

## Phase 3: Phone Mount & Android Brain (`model/`, `brain/`)

- [ ] Capture torso/head mounting interface via calipers and/or photogrammetry (`model/scans/`)
- [ ] Design and 3D-print the Samsung Galaxy A53 5G mount (clear camera FoV, clear stereo speakers/mic, strain-relieved right-angle USB-C cable)
- [ ] Stand up Android brain service (Termux + Termux:API or Kotlin companion):
  - Persistent BLE client to ESP32 bridge
  - Local HTTP/WebSocket API + mobile/web remote control UI
  - Camera stream + audio TTS/STT + playful behaviours / AI agent hook

## Phase 4: Automatic Recharging Dock (`docs/hardware/docking.md`, `model/`, `brain/`)

- [ ] Build low-profile funnel dock with isolated left/right foot contact plates and smart/current-limited supply
- [ ] Add foot contact brushes/pogo pins + reverse-polarity protection on the robot
- [ ] Mount AprilTag on the dock and calibrate A53 ultra-wide camera pose estimation
- [ ] Implement and tune the `SEEK_DOCK -> APPROACH_DOCK -> SEAT_ON_CONTACTS -> CHARGING -> UNDOCK` state machine
