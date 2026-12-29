# Power, Battery Replacement, and Ballast

## Stock Power Baseline

- **Stock supply**: 4× D-cell alkaline batteries (2 in each foot), wired in series for **6.0 V nominal** (`~4.8–6.4 V` across discharge).
- **Internal rails**:
  - `6 V` unregulated battery rail directly drives the 7 DC motors via 4 H-bridges.
  - `3.3 V` onboard regulator (~100 mA max) powers the WowWee MCU, IR receiver, and LEDs. **Do not power external hardware from the robot's 3.3 V rail.**
- **Foot ballast mass**: Four alkaline D-cells weigh roughly `550–600 g` total, seated at the lowest point of the chassis. The passive wobble-walk gait depends on that low centre of gravity.

## Added Payload: Samsung Galaxy A53 5G

Verified reference specifications for Samsung Galaxy A53 5G (`SM-A536x`):

| Parameter | Spec | Impact |
|---|---|---|
| Dimensions | `159.6 × 74.8 × 8.1 mm` | Tall relative to v1 torso; verify chest vs backpack mounting clearance |
| Mass | `189 g` | Mounted high on torso/head; directly shifts centre of gravity upward |
| Internal battery | `5000 mAh` Li-Ion | Phone can run independently during short motor spikes, reducing brownout risk |
| Wired charging | USB Type-C 2.0, up to `25 W` | Dedicated charging port (why bridge uses BLE, not USB-OTG) |
| Wireless charging | **None (no Qi)** | Auto-docking must charge the phone via its USB-C port (or a slim USB-C Qi receiver pad only if mechanical contacts prove impractical) |

> Verify the exact physical handset model number before cutting mounts or buying power hardware.

## Why Off-the-Shelf USB Power Banks Are Tricky

Replacing the 4× D-cells with consumer 5 V USB power banks is tempting because they include cells, charging, and protection in one box, but most consumer banks fail this build in three ways:

1. **Low-current auto-shutoff**: When the Robosapien is idle, draw can drop below `50–100 mA` and the bank cuts output.
2. **Pass-through brownouts**: Most banks briefly interrupt 5 V output when external charging power connects or disconnects, resetting the ESP32 and Robosapien on dock arrival.
3. **Voltage and stall-current sag**: `5.0 V` is below the `6.0 V` nominal battery pack, and simultaneous walking + arm motors produce multi-amp current spikes (`[TBD - measure peak current on bench]`). Cheap 5 V boost converters sag or trip overcurrent protection, triggering the Robosapien's low-battery shutdown.

## Power Architecture Options

### Option A (Recommended): Custom 2S Foot Pack + Dual Buck Converters

- **Cells**: 2S LiFePO4 (`6.4 V` nominal, `5.0–7.2 V` range, virtually identical to 4× D-cells) **or** 2S Li-ion (`7.4 V` nominal, `6.0–8.4 V`) using 18650/21700 cells split evenly across both feet (1S per foot wired in series across the leg harness, or parallel 2S packs with a proper 2S BMS).
- **Motor rail**: Direct from 2S LiFePO4 (check `7.2 V` full-charge tolerance on bench first) or via a high-current `6.0 V / 5 A` synchronous buck converter from 2S Li-ion.
- **Logic & phone charge rail**: Dedicated `5.0 V / 3 A` buck converter feeding the ESP32 (via its onboard 3.3 V LDO) and a short right-angle USB-C cable into the A53.
- **Charging**: External dock feeds regulated charging voltage (`7.3 V` CC/CV for 2S LiFePO4 or `8.4 V` CC/CV for 2S Li-ion, or `12 V` into an onboard buck-charger) through foot/heel dock contacts directly into the BMS charging port. True uninterrupted operation while docked.
- **Telemetry**: ESP32 reads pack voltage through a resistor divider onto an ADC pin and reports battery percentage and dock voltage over BLE to the phone.

### Option B (Faster Prototype): Always-On UPS Power Bank + Dedicated Motor Supply

- Only viable if you pick a pack explicitly engineered for **uninterrupted pass-through (UPS mode)** and **no low-current shutoff** (for example, Pi UPS / MakerFocus / Waveshare 18650 UPS boards or verified always-on packs).
- Still requires **matching ballast mass in the feet** (steel/lead/coin weights or placing the cells inside the foot cavities) so the `189 g` phone does not make the robot tip over while walking.

## Bench Measurements Needed

- [ ] Weigh stock Robosapien v1 without batteries: `[TBD] g`
- [ ] Weigh 4× D-cells installed: `[TBD] g`
- [ ] Measure idle current at `6.0 V`: `[TBD] mA`
- [ ] Measure peak current during walking + arms at `6.0 V`: `[TBD] A`
- [ ] Confirm minimum stable motor supply voltage before Robosapien low-battery cutoff triggers: `[TBD] V`
- [ ] Measure available internal volume inside each foot battery bay (`L × W × H`): `[TBD] mm`
