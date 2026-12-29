# Android Brain (`brain/`)

Software running on the mounted **Samsung Galaxy A53 5G** to provide vision, audio, high-level control, playful behaviours, and autonomous return-to-dock.

## Hardware Capabilities Available on the A53 5G

- **Compute**: Exynos 1280 (8-core ARM64), 6–8 GB RAM, 128–256 GB storage + microSD
- **Vision**: 64 MP main (81° FoV, OIS), **12 MP ultra-wide (123° FoV)** ideal for indoor AprilTag docking, 32 MP front camera
- **Audio**: Stereo speakers and microphones (no 3.5 mm jack)
- **Motion & Orientation**: Accelerometer, gyroscope, magnetometer/compass
- **Comms**: Bluetooth 5.1 (BLE client to `bridge/esp32`), dual-band Wi-Fi ac, optional cellular

## Planned Software Architecture

1. **BLE Transport Client**: Maintains a persistent, auto-reconnecting BLE GATT connection to the ESP32 bridge, sends commands from `protocol/commands.json`, and ingests battery/dock telemetry.
2. **Control API & UI**: Local HTTP/WebSocket server on the phone exposing command execution, camera preview, telemetry, and sequences.
3. **Vision & Docking Controller**: AprilTag detection (OpenCV) running against the ultra-wide camera feed to drive the docking state machine in `docs/hardware/docking.md`.
4. **Audio & Play Layer**: TTS/STT, sound effects, wake-word / voice commands, and optional LLM/agent integration.

## Runtime Approach

Start with **Termux + Termux:API** (Python, FastAPI, `bleak` or native BLE helper, OpenCV) for fast iteration over SSH and git. Note that raw BLE access inside unrooted Termux can be restricted on modern Android versions, so validate BLE access on the actual A53 early in Phase 3; if Termux BLE is blocked, run a tiny Kotlin companion service for BLE + CameraX and bridge locally to Python over `localhost` WebSocket.
