# Robosapien

Modernising a stock **WowWee Robosapien v1** without reworking its mechanical kinematics.

The target architecture mounts a **Samsung Galaxy A53 5G** as the robot's brain (camera, audio, Wi-Fi, vision, behaviours), bridged over **BLE** to a tiny **ESP32** wired directly into the Robosapien's internal `IR-OUT` baseband line, powered by rechargeable foot battery packs with vision-guided automatic docking.

Originally forked from Carl Monk's (`@ForToffee`) Raspberry Pi wire-tap project.

## Repository Structure

```text
.
├── protocol/           # Canonical Robosapien v1 IR command table & timing (commands.json)
├── bridge/
│   ├── esp32/          # Target ESP32 BLE GATT + RMT baseband wire-tap bridge
│   └── pi-legacy/      # Cleaned-up legacy Raspberry Pi (pigpio + Flask) bench fallback
├── brain/              # Android (Samsung Galaxy A53 5G) control, vision, audio & docking logic
├── model/              # 3D model survey, caliper measurements, CAD sources & STL exports
├── hardware/           # BOM, wiring and electrical notes
├── docs/               # System architecture, ADRs, hardware design guides & roadmap
└── tests/              # Automated protocol & legacy bridge unit tests
```

## Key Docs

- [System Architecture & ADRs](docs/architecture.md)
- [Direct IR Wire Tap (`IR-OUT`)](docs/hardware/wire-tap.md)
- [Power, Battery Replacement, and Foot Ballast](docs/hardware/power-and-ballast.md)
- [Automatic Recharging & Docking](docs/hardware/docking.md)
- [3D Model Survey & CAD Plan](model/README.md)
- [Physical Measurements Sheet](model/measurements.md)
- [Build Roadmap](docs/roadmap.md)

## Running Tests

```bash
python3 -m unittest discover -s tests -v
```

To also run the Flask API tests for `bridge/pi-legacy`:

```bash
uv run --with flask python3 -m unittest discover -s tests -v
```
