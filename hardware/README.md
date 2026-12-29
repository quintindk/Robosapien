# Hardware, Tools & BOM (`hardware/`)

Shopping list, South African supplier options, bill of materials, and electrical planning for the Robosapien v1 modernisation.

## South African Supplier Options (Stock & Prices Verified 2026-12-29)

December festive stock is thin on compact ESP32-C3/S3 boards across Micro Robotics, PiShop, Netram, and Neotronics (and several SA stores reopen around 6 January 2027). The links below reflect live stock checked on 29 December 2026.

### Best Single Cart for Tools & Prototyping Parts: **PiShop.co.za**

| Item | Price (Inc VAT) | Stock (2026-12-29) | Link |
|---|---|---|---|
| Digital Vernier Caliper 150 mm (carbon steel, hard case) | `R219.90` | 24 in stock | https://www.pishop.co.za/store/testmeasure/digital-vernier-caliper-150mm-with-plastic-case |
| 600-Piece 1/4 W 1% Metal Film Resistor Kit (30 values, 10 Ω–1 MΩ, box) | `R169.90` | 12 in stock | https://www.pishop.co.za/store/electronic-parts-kits-and-bundles/600-14w-resistor-kit-10---1mohm-30-resistances |
| 120-Piece 10 cm Breadboard Jumper Kit (40 M-M, 40 F-F, 40 M-F) | `R79.90` | 70 in stock | https://www.pishop.co.za/store/electronic-parts-kits-and-bundles/120pcs-20cm-color-breadboard-jumper-cable-wire-kit |
| LCD Digital Multimeter (AC/DC, 10 A DC, buzzer, probes; needs 9 V cell) | `R69.90` | 23 in stock | https://www.pishop.co.za/store/testmeasure/lcd-digital-multimeter-acdc-7501000v-with-probe-3951 |

> Note: PiShop's 600-piece resistor kit includes `1 kΩ`, `100 kΩ`, `47 kΩ`, `20 kΩ`, and `10 kΩ` (not `33 kΩ`), so use a `100 kΩ / 47 kΩ` or `100 kΩ / 20 kΩ` divider for the ESP32 battery ADC. If you want hardened stainless-steel calipers rather than carbon steel, Adendorff Machinery Mart carries the [MAC AFRIC 150 mm Digital Vernier Calliper (`R375.00`)](https://www.adendorff.co.za/mac-afric-150-mm-digital-vernier-calliper-eaverd151).

### ESP32 Boards & Kits (In Stock Right Now)

| Supplier | Item | Price (Inc VAT) | Stock (2026-12-29) | Notes | Link |
|---|---|---|---|---|---|
| **ElectronicsFG** (Faerie Glen, Pretoria) | ESP32-C3 SuperMini (USB-C, BLE 5.0, 22.5×18 mm) | `R252.37` | In stock | Compact target board in stock today, but ~2× Micro Robotics' restock price | https://www.electronicsfg.co.za/esp32-c3-supermini-development-board-iot-wireless-s5347 |
| **RoboFactory.co.za** | ESP32-S NodeMCU Dev Board | `R156.00` | 17 in stock | Larger WROOM dev board; great for bench work now (pair with [RoboCentrix Electronics Starter Kit `R176.00`](https://www.robofactory.co.za/arduino-compatible-kits/1211-electronics-component-starter-kit-robocentrix.html) and [XL830L Multimeter `R136.00`](https://www.robofactory.co.za/multimeters/569-xl830l-lcd-digital-multimeter.html)) | https://www.robofactory.co.za/esp-controllers/464-esp32-s-nodemcu-development-board.html |
| **Micro Robotics** (Centurion & Stellenbosch) | ESP32-DEV 30-Pin / ESP32 Express Mini Kit (`EXP32-EXP-MINI`) | `R112.70` / `R368.00` | In stock (both branches) | Good local pickup option; `ESP32-C3-SMINI-V2` (`R112.70`) is currently out of stock until restock | https://www.robotics.org.za/EXP32-EXP-MINI |

## Full System BOM (Draft)

| Category | Item | Notes | Status |
|---|---|---|---|
| Bridge MCU | ESP32-C3 SuperMini / ESP32-S3 Mini (or ESP32-S bench board) | Avoid ESP8266 (no BLE) | To order |
| Wire-tap protection | `1 kΩ` 1/4 W resistor + Dupont / JST lead | Series protection on `IR-OUT` | To order |
| Brain | Samsung Galaxy A53 5G (verify exact model in Settings) | `159.6 × 74.8 × 8.1 mm`, `189 g`, USB-C, BLE 5.1, no Qi | On hand |
| Phone charge cable | Short right-angle USB-C cable | Size after chest dummy clearance test | Pending Phase 2/3 |
| Power pack | 2S LiFePO4 or 2S Li-ion (18650/21700) + 2S BMS (or verified UPS pack) | Evaluate photographed `~112 × 70 mm` black pack label/specs first; preserve foot ballast mass | Pending bench tests |
| Voltage regulation | `6.0 V / 5 A` buck (if 2S Li-ion) + `5.0 V / 3 A` buck (phone + ESP32) | Synchronous high-efficiency bucks | Pending power choice |
| Telemetry | `100 kΩ / 47 kΩ` (or `20 kΩ`) divider + `100 nF` filter cap | Keeps pack voltage safely below ESP32 ADC ceiling | Pending power choice |
| Docking contacts | Brass/copper dock plates + spring pogo/brush contacts + Schottky/MOSFET protection | Isolated left (`+`) and right (`-`) foot contacts | Phase 4 |

## Detailed Guides

- Direct IR wire tap: [docs/hardware/wire-tap.md](../docs/hardware/wire-tap.md)
- Power and foot ballast: [docs/hardware/power-and-ballast.md](../docs/hardware/power-and-ballast.md)
- Docking and auto-recharge: [docs/hardware/docking.md](../docs/hardware/docking.md)
