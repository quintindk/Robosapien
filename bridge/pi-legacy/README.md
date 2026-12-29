# Legacy Raspberry Pi Bridge (`pigpio` + Flask)

This is the cleaned-up 2022 Raspberry Pi Zero W wire-tap bridge, kept as a bench fallback while the target ESP32 BLE bridge (`bridge/esp32`) is built.

## Prerequisites

- Raspberry Pi (pre-Pi 5 Broadcom GPIO with `pigpiod` support)
- Direct wire tap from GPIO `21` (configurable via `ROBO_GPIO_PIN`) to Robosapien `IR-OUT`, plus common `GND`
- `pigpiod` running (`sudo pigpiod`)

## Usage

```bash
pip install -r bridge/pi-legacy/requirements.txt
ROBO_HOST=0.0.0.0 ROBO_GPIO_PIN=21 python3 bridge/pi-legacy/app.py
```

### Endpoints

- `GET /`: Health check and configured GPIO pin
- `GET /commands`: All valid command names and hex codes from `protocol/commands.json`
- `POST /send`: Send a command using JSON (`{"code": "PLAY_Roar"}`) or form data (`code_to_send=PLAY_Roar`)

## Environment Variables

| Variable | Default | Purpose |
|---|---|---|
| `ROBO_GPIO_PIN` | `21` | BCM GPIO pin wired to Robosapien `IR-OUT` |
| `ROBO_HOST` | `127.0.0.1` | Bind address |
| `ROBO_PORT` | `5000` | HTTP port |
| `ROBO_DEBUG` | `false` | Enable Flask debug mode (keep `false` on untrusted networks) |
