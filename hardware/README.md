# Hardware & BOM (`hardware/`)

Bill of materials, electrical schematics, and power wiring notes for the Robosapien v1 modernisation.

## Planned Components (Draft BOM)

| Category | Item | Notes | Status |
|---|---|---|---|
| Bridge MCU | ESP32-C3 SuperMini or Seeed XIAO ESP32-C3 | BLE 5.0 + RMT + ADC, 3.3 V native logic | To procure / confirm |
| Wire-tap protection | `1 kΩ` 1/4 W resistor + JST/header lead | Series protection on `IR-OUT` | On hand / standard |
| Brain | Samsung Galaxy A53 5G | Verify exact SM-A536x model & OS version | On hand |
| Phone charge cable | Short right-angle USB-C cable | Low profile for torso mount | To size after mount CAD |
| Power pack | 2S LiFePO4 or 2S Li-ion (18650/21700) + 2S BMS | Sized to fit foot bays; see `docs/hardware/power-and-ballast.md` | Pending bench measurements |
| Voltage regulation | `6.0 V / 5 A` buck (if 2S Li-ion) + `5.0 V / 3 A` buck (phone + ESP32) | Synchronous high-efficiency bucks | Pending power choice |
| Telemetry | Resistor divider (e.g. `100 kΩ / 33 kΩ`) + `100 nF` filter cap | Pack voltage to ESP32 ADC (< 3.3 V max) | Pending power choice |
| Docking contacts | Brass/copper dock plates + spring pogo/brush contacts + Schottky/MOSFET protection | Isolated left (`+`) and right (`-`) foot contacts | Phase 4 |

## Detailed Guides

- Direct IR wire tap: [docs/hardware/wire-tap.md](../docs/hardware/wire-tap.md)
- Power and foot ballast: [docs/hardware/power-and-ballast.md](../docs/hardware/power-and-ballast.md)
- Docking and auto-recharge: [docs/hardware/docking.md](../docs/hardware/docking.md)
