# Physical Measurements & Mass Sheet

Fill in the `[TBD]` values with digital calipers and a kitchen scale on the unboxed Robosapien v1 before designing `model/cad/` parts.

## Phone Payload (Verified Reference: Samsung Galaxy A53 5G, SM-A536x)

> Confirm the exact model code in **Settings -> About phone** before printing tight-fit cradles.

| Dimension / Property | Value | Notes |
|---|---|---|
| Height | `159.6 mm` | Verify with/without case |
| Width | `74.8 mm` | |
| Thickness (body) | `8.1 mm` | Measure camera island protrusion separately: `[TBD] mm` |
| Mass | `189 g` | |
| USB-C connector clearance needed | `[TBD] mm` | Measure right-angle USB-C plug protrusion |
| Rear main + ultra-wide camera centre | `[TBD] mm` from top / left edge | Keep clear of mount frame (123° UW FoV!) |
| Front camera centre | `[TBD] mm` from top / left edge | |
| Power / volume button span | `[TBD] mm` from top edge | Avoid accidental presses in cradle |

## Robosapien v1 Mass Baseline

| Component | Mass | Notes |
|---|---|---|
| Stock robot (no batteries) | `[TBD] g` | |
| 4× D-cell batteries | `[TBD] g` | Typically ~550–600 g total across both feet |
| Stock robot (ready to walk) | `[TBD] g` | |
| Target replacement foot pack + ballast | `[TBD] g` | Match or slightly exceed stock foot mass to offset `189 g` torso phone |

## Robosapien v1 Mounting & Cavity Dimensions

### Torso (Chest / Back)

| Feature | Measurement | Notes |
|---|---|---|
| Torso width (between shoulder joints at full arm clearance) | `[TBD] mm` | Check arms raised, lowered, and swept inward |
| Chest height (waist pivot to neck collar) | `[TBD] mm` | Compare against `159.6 mm` phone height (portrait vs landscape!) |
| Internal chest PCB cavity clearance (`W × H × D`) | `[TBD] mm` | For ESP32 + buck converters |
| Back shell screw boss pattern (`X × Y` spacing, thread size) | `[TBD] mm` | Primary non-destructive mount points |

### Head / Neck

| Feature | Measurement | Notes |
|---|---|---|
| Head height / width / depth | `[TBD] mm` | |
| Neck post diameter & attachment screws | `[TBD] mm` | |

### Feet & Battery Bays (Each Foot)

| Feature | Measurement | Notes |
|---|---|---|
| Overall foot footprint (`L × W`) | `[TBD] mm` | Sets dock funnel width |
| Stance outer width (left outer edge to right outer edge) | `[TBD] mm` | |
| Inner gap between feet during walking swing | `[TBD] mm` | Sets dock centre divider / pad isolation gap |
| Foot sole clearance to floor during walk cycle | `[TBD] mm` | Critical for dock lip height and contact brush drag |
| Internal battery bay (`L × W × H`) | `[TBD] mm` | Compare against 18650 (`65 × 18 mm`) or 21700 (`70 × 21 mm`) |
| Battery cover screw / latch geometry | `[TBD]` | Reference Printables `90893` STL |
