# Hardware, Tools & BOM (`hardware/`)

Shopping list, South African supplier options, bill of materials, and electrical planning for the Robosapien v1 modernisation.

## South African Supplier Options (Stock & Prices Verified 2026-12-29)

December festive stock is thin on compact ESP32-C3/S3 boards across Micro Robotics, PiShop, Netram, and Neotronics (and several SA stores reopen around 6 January 2027). The links below reflect live stock checked on 29 December 2026.

### Nationwide Delivery Policies

| Supplier | Delivery | Couriers & Rates | Collection | Policy |
|---|---|---|---|---|
| **PiShop.co.za** | Yes (SA & regional) | Flat Rate `R120.00`, Courier Guy `R140.00`, Aramex `R140.00` (inc VAT, insured in SA), plus Fastway/DHL | Free personal or own-courier pickup | https://www.pishop.co.za/store/shipping-policy |
| **ElectronicsFG** | Yes (nationwide SA) | Courier Guy / Fastway from `R89.00` inc VAT (`R77.39` ex VAT), Economy 2–5 business days, Express 1–3 business days | Faerie Glen, Pretoria branch | https://www.electronicsfg.co.za/delivery |
| **RoboFactory.co.za** | Yes (nationwide SA) | The Courier Guy, `R140.00` main centres / `R186.00` outlying, 1–3 business days (best-effort same-day before 13:00) | Store pickup | https://www.robofactory.co.za/content/1-delivery |
| **Micro Robotics** | Yes (nationwide SA) | Nationwide courier calculated at checkout | Centurion & Stellenbosch branches | https://www.robotics.org.za/ |

### Cart 1 — Tools & Prototyping Parts: **PiShop.co.za**

| Item | Price (Inc VAT) | Stock (2026-12-29) | Link |
|---|---|---|---|
| Digital Vernier Caliper 150 mm (carbon steel, hard case) | `R219.90` | 24 in stock | https://www.pishop.co.za/store/testmeasure/digital-vernier-caliper-150mm-with-plastic-case |
| 600-Piece 1/4 W 1% Metal Film Resistor Kit (30 values, 10 Ω–1 MΩ, box) | `R169.90` | 12 in stock | https://www.pishop.co.za/store/electronic-parts-kits-and-bundles/600-14w-resistor-kit-10---1mohm-30-resistances |
| 120-Piece 10 cm Breadboard Jumper Kit (40 M-M, 40 F-F, 40 M-F) | `R79.90` | 70 in stock | https://www.pishop.co.za/store/electronic-parts-kits-and-bundles/120pcs-20cm-color-breadboard-jumper-cable-wire-kit |
| LCD Digital Multimeter (AC/DC, 10 A DC, buzzer, probes, needs 9 V cell) | `R69.90` | 23 in stock | https://www.pishop.co.za/store/testmeasure/lcd-digital-multimeter-acdc-7501000v-with-probe-3951 |

> Note: PiShop's 600-piece resistor kit includes `1 kΩ`, `100 kΩ`, `47 kΩ`, `20 kΩ`, and `10 kΩ` (not `33 kΩ`), so use a `100 kΩ / 47 kΩ` or `100 kΩ / 20 kΩ` divider for the ESP32 battery ADC. PiShop only carries bare soldering irons (`Soldering Iron 60W` at `R49.90`, 2 in stock, or bare `908S 80W` LCD iron at `R799.91`) and a smaller `25×35 cm` pad (`R89.90`), so the soldering kit and full-bench `600×500 mm` ESD mat are paired with the ESP32 order at ElectronicsFG. If you want hardened stainless-steel calipers rather than carbon steel, Adendorff Machinery Mart carries the [MAC AFRIC 150 mm Digital Vernier Calliper (`R375.00`)](https://www.adendorff.co.za/mac-afric-150-mm-digital-vernier-calliper-eaverd151).

### Cart 2 — ESP32 Boards, Soldering Kit & ESD Desk Mat (In Stock Right Now)

| Supplier | Item | Price (Inc VAT) | Stock (2026-12-29) | Notes | Link |
|---|---|---|---|---|---|
| **ElectronicsFG** | ESP32-C3 SuperMini (USB-C, BLE 5.0, 22.5×18 mm, `S5347`) | `R252.37` | In stock | Compact target board available now, ~2× Micro Robotics' restock price | https://www.electronicsfg.co.za/esp32-c3-supermini-development-board-iot-wireless-s5347 |
| **ElectronicsFG** | 60W Adjustable-Temp Soldering Iron Kit (`H0457`, 200–450 °C) | `R439.74` | In stock | Includes 900M tips, ESD-15 tweezers, steel Y-stand, desoldering pump, and 60/40 rosin-core solder wire (check if a 2-pin EU-to-SA plug adapter is needed) | https://www.electronicsfg.co.za/60w-electric-soldering-iron-kit-adjustable-temperature-welding-starter-tool-h0457 |
| **ElectronicsFG** | Velleman Anti-Static ESD Rubber Desk Mat (`VS210`, `600×500 mm`, grounding cord) | `R1,011.08` | In stock | Pliable 2 mm ESD-safe rubber bench mat, `200–300 °C`, `990 g` | https://www.electronicsfg.co.za/anti-static-mat-grey-with-grounding-cord-600-x-500-mm-vs210 |
| **RoboFactory.co.za** | ESP32-S NodeMCU Dev Board + 15-in-1 Soldering Kit + 30×20 cm Pad | `R156.00` / `R387.00` / `R135.00` | 17 / 6 / 35 | Alternative bench bundle with [15-in-1 Soldering Kit](https://www.robofactory.co.za/soldering/680-soldering-iron-tool-kit-set-15-in-1.html), [30×20 cm Pad](https://www.robofactory.co.za/soldering/740-30-x-20cm-heat-resistant-soldering-station-pad.html), [RoboCentrix Starter Kit `R176.00`](https://www.robofactory.co.za/arduino-compatible-kits/1211-electronics-component-starter-kit-robocentrix.html), and [XL830L Multimeter `R136.00`](https://www.robofactory.co.za/multimeters/569-xl830l-lcd-digital-multimeter.html) (no digital calipers) | https://www.robofactory.co.za/esp-controllers/464-esp32-s-nodemcu-development-board.html |
| **Micro Robotics** | ESP32-DEV 30-Pin / ESP32 Express Mini Kit (`EXP32-EXP-MINI`) | `R112.70` / `R368.00` | In stock (both branches) | Good Centurion/Stellenbosch pickup option (`ESP32-C3-SMINI-V2` at `R112.70` is out of stock until restock) | https://www.robotics.org.za/EXP32-EXP-MINI |

## Full System BOM (Draft)

| Category | Item | Notes | Status |
|---|---|---|---|
| Bridge MCU | `2×` ESP32-C3 SuperMini (`S5347`, USB-C, BLE 5.0) | ElectronicsFG order | Ordered (2026-12-29) |
| Wire-tap protection | 600-pc 1/4 W Resistor Kit (`1 kΩ`, `100 kΩ`, `47 kΩ`, `20 kΩ`) + 120-pc Dupont Jumpers | PiShop order, series protection on `IR-OUT` + ADC divider | Ordered (2026-12-29) |
| Bench tools | 150 mm Digital Vernier Caliper, LCD Multimeter (needs 9 V cell), 60 W Soldering Kit (`H0457`), Velleman `VS210` `600×500 mm` ESD Mat | PiShop + ElectronicsFG orders | Ordered (2026-12-29) |
| Brain | Samsung Galaxy A53 5G (verify exact model in Settings) | `159.6 × 74.8 × 8.1 mm`, `189 g`, USB-C, BLE 5.1, no Qi | On hand |
| Phone charge cable | Short right-angle USB-C cable | Size after chest dummy clearance test | Pending Phase 2/3 |
| Power pack | 2S LiFePO4 or 2S Li-ion (18650/21700) + 2S BMS (or verified UPS pack) | Evaluate photographed `~112 × 70 mm` black pack label/specs first; preserve foot ballast mass | Pending bench tests |
| Voltage regulation | `6.0 V / 5 A` buck (if 2S Li-ion) + `5.0 V / 3 A` buck (phone + ESP32) | Synchronous high-efficiency bucks | Pending power choice |
| Telemetry | `100 kΩ / 47 kΩ` (or `20 kΩ`) divider + `100 nF` filter cap | Resistors ordered (`100 nF` cap still needed) | Partial (resistors ordered) |
| Docking contacts | Brass/copper dock plates + spring pogo/brush contacts + Schottky/MOSFET protection | Isolated left (`+`) and right (`-`) foot contacts | Phase 4 |

## Detailed Guides

- Direct IR wire tap: [docs/hardware/wire-tap.md](../docs/hardware/wire-tap.md)
- Power and foot ballast: [docs/hardware/power-and-ballast.md](../docs/hardware/power-and-ballast.md)
- Docking and auto-recharge: [docs/hardware/docking.md](../docs/hardware/docking.md)
