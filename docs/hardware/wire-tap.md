# Direct IR Wire Tap (`IR-OUT`)

## Overview

Instead of driving a 39.2 kHz optical IR LED, this build wires a microcontroller GPIO directly to the demodulated IR signal line (`IR-OUT`) on the Robosapien v1 main PCB. The stock IR receiver sits in the robot's head and feeds baseband active-low pulses down a wiring harness to the main board in the torso.

Primary references:
- AiboHack Robosapien IR Codes (mirror: https://markcra.com/robot/ir_codes.php)
- Carl Monk (`@ForToffee`) teardown and Pi Zero wire tap: https://fortoffee.org.uk/2016/06/embedding-a-pizero-in-a-robosapien/

## Physical Connection

- **Signals needed**: `IR-OUT` and `GND` (common ground between the microcontroller and the Robosapien main board).
- **Non-invasive bench test**: On the head wiring connector, ForToffee documented **white = `IR-OUT`** and **grey = `GND`**. Wire colours can vary across production revisions, so verify continuity and idle voltage with a multimeter before powering on.
- **Logic level**: The Robosapien v1 regulates its 6 V battery rail down to **3.3 V** (~100 mA max) for the control board and IR receiver. Both Raspberry Pi GPIO and ESP32 GPIO are native 3.3 V logic.
- **Protection**: Put a **1 kΩ series resistor** between the ESP32 GPIO and `IR-OUT`. If the head IR receiver stays connected in parallel, the series resistor prevents bus contention if both the IR demodulator and the MCU drive the line simultaneously. If you do not need the stock physical remote, disconnect the head IR receiver output cleanly.

## Baseband Waveform Specification

All timings are multiples of a 1200 Hz bit clock (`1 cycle = 833 µs`). The signal is **active-low** and **idles HIGH (`3.3 V`)**.

```text
Idle   Start (8 low)    Bit 1 (4 hi, 1 lo)   Bit 0 (1 hi, 1 lo)   Idle
────┐                  ┌──────────┐         ┌──┐                 ┌────
    │                  │          │         │  │                 │
    └──────────────────┘          └─────────┘  └─────────────────┘
      <--- 6664 µs ---> <-3332µs-> <-833µs-> 833 833
```

1. **Idle**: Hold line HIGH (`1`).
2. **Start pulse**: Pull LOW (`0`) for `8 × 833 µs = 6664 µs`.
3. **8 data bits (MSB first)**:
   - Valid v1 commands are `0x80`–`0xFF` (MSB is always `1`).
   - Bit `1`: HIGH for `4 × 833 µs` (`3332 µs`), then LOW for `1 × 833 µs` (`833 µs`).
   - Bit `0`: HIGH for `1 × 833 µs` (`833 µs`), then LOW for `1 × 833 µs` (`833 µs`).
4. **End of frame**: Return HIGH (`1`) and hold idle. There is no explicit stop bit.

### Note on Legacy `robo.py` vs Clean ESP32 RMT Implementation

- The original 2016 `robo.py` prepended `8` cycles HIGH before the `8`-cycle LOW start pulse and appended a trailing `8` cycles HIGH + `8` cycles LOW before pulling the pin back HIGH. The Robosapien ignores the trailing idle pulse, so `bridge/pi-legacy/robo.py` retains the tested wave shape for backwards compatibility.
- The new ESP32 RMT implementation (`bridge/esp32`) should emit the clean AiboHack frame: Start LOW `8` cycles, 8 data bits MSB first, then return HIGH and hold idle.

## Bench Verification Checklist

- [ ] Confirm `GND` and `IR-OUT` pinout on the unboxed robot with a multimeter.
- [ ] Confirm idle voltage on `IR-OUT` is ~3.3 V relative to `GND`.
- [ ] Confirm 1 kΩ series resistor does not prevent reliable command reception.
- [ ] Verify wake-up (`0xB1`), arm motion (`0x81` / `0x84`), and quiet keep-alive (`0xEF` or `0xFB`).
