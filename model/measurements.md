# Physical Measurements & Mass Sheet

Every dimension carries a provenance tag:
- `[REF]` Published manufacturer specification
- `[PHOTO_EST]` Provisional estimate from the 2026-12-29 ruler photos (subject to parallax; **not** for final print tolerances)
- `[BENCH]` Direct ruler, scale, or digital caliper measurement on the physical hardware

Full photo audit: [reviews/2026-12-29-initial-photo-review.md](reviews/2026-12-29-initial-photo-review.md).

## Phone Payload (Reference: Samsung Galaxy A53 5G, `SM-A536x`)

> Confirm the exact model code in **Settings -> About phone** before printing tight-fit cradles.

| Dimension / Property | Value | Provenance / Notes |
|---|---|---|
| Height | `159.6 mm` (`~161 mm` in photo `073231`) | `[REF]` / `[PHOTO_EST]` near-coplanar; verify with intended case |
| Width | `74.8 mm` (`~75–80 mm` in photo `073231`) | `[REF]` / `[PHOTO_EST]` |
| Thickness (body) | `8.1 mm` | `[REF]`; measure camera-island protrusion separately: `[TBD]` |
| Mass | `189 g` | `[REF]`; re-weigh with case + USB-C plug: `[TBD] g` |
| Right-angle USB-C plug protrusion + cable bend | `[TBD] mm` | `[BENCH]` needed for waist/head clearance test |
| Rear main + 123° ultra-wide camera centres | `[TBD] mm` from top & left edges | `[BENCH]` with calipers |
| Front camera centre | `[TBD] mm` from top & left edges | `[BENCH]` with calipers |
| Power / volume button span & speaker grilles | `[TBD] mm` from top edge | `[BENCH]` with calipers |

## Candidate Black Battery Pack (Photo `20261220_073442`)

| Property | Value | Provenance / Notes |
|---|---|---|
| Length | `~112 mm` | `[PHOTO_EST]` (top surface above ruler plane) |
| Width | `~70 mm` | `[PHOTO_EST]` |
| Thickness | `[TBD] mm` | `[BENCH]` |
| Mass | `[TBD] g` | `[BENCH]` |
| Label ratings (Wh/mAh, V/A output, ports) | `[TBD]` | Photograph label and ports; test low-current shutoff & UPS pass-through |

## Robosapien v1 Mass Baseline

| Component | Mass | Notes |
|---|---|---|
| Stock robot (no batteries) | `[TBD] g` | Weigh on kitchen scale |
| Left foot cells (2× D-cell) | `[TBD] g` | Check left/right symmetry |
| Right foot cells (2× D-cell) | `[TBD] g` | |
| Stock robot (ready to walk) | `[TBD] g` | Baseline before adding `~189 g` chest dummy |

## Robosapien v1 Mounting & Cavity Dimensions

### Torso, Arms & Waist

| Feature | Value | Provenance / Notes |
|---|---|---|
| Outer shoulder cap span | `~230–245 mm` | `[PHOTO_EST]` (parallax; NOT free chest width) |
| Yellow chest width near arm-wire exits | `~140–150 mm` | `[PHOTO_EST]` (parallax) |
| Head width | `~60–70 mm` | `[PHOTO_EST]` (parallax) |
| Free chest width between moving arms & loose wire loops | `[TBD] mm` | `[BENCH]` capture via front/side motion video |
| Collar-to-waist height (above moving waist joint) | `[TBD] mm` | `[BENCH]` go/no-go check for `160 mm` portrait phone |
| Fore/aft torso stand-off & internal PCB cavity (`W × H × D`) | `[TBD] mm` | `[BENCH]` with calipers |
| Back shell screw boss pattern (`X × Y`, thread, depth) | `[TBD] mm` | `[BENCH]` with calipers |

### Feet & Battery Bays (Both Feet)

| Feature | Value | Provenance / Notes |
|---|---|---|
| Outer foot shell length (heel to toe) | `~165–170 mm` | `[PHOTO_EST]` from `073452` (outer shell only) |
| Outer foot width & stance outer width | `[TBD] mm` | `[BENCH]` sets dock funnel width |
| Inner gap between feet during walk swing | `[TBD] mm` | `[BENCH]` sets dock pad isolation gap |
| Foot sole clearance to floor during walk cycle | `[TBD] mm` | `[BENCH]` sets max dock lip height |
| Battery bay opening & narrowest interior (`L × W × closed-lid D`) | `[TBD] mm` | `[BENCH]` with calipers, including ribs, springs & latch intrusion |

---

## Capture Checklist (Do Before Calipers Arrive)

- [ ] **Square-on chassis photos** (front, rear, left side, right side, overhead) with the camera lens centred on the feature and the 300 mm ruler propped to the **same depth plane** as that feature.
- [ ] **Motion sweep video** (front and side) running arm raise/in/out and waist tilt/lean, noting the closest approach of hands and loose black arm wiring loops.
- [ ] **Handset & pack photos**: exact model screen (*Settings -> About phone*), rear & all edges of phone (with case + USB-C plug), plus label, ports, and side thickness of the black battery pack.
- [ ] **Foot sole photos**: both feet from underneath, battery doors closed and open, plus square-on bay view with a ruler or cut card template checking the narrowest opening.
- [ ] **Scale & dummy gait check**: weigh robot, D-cells per foot, phone, and black pack. Tape a full-size cardboard template (`160 × 75 mm`) and then a `~189 g` dummy weight low and centred on the chest (keeping stock D-cells in the feet) and test walking, turning, and arm sweeps.
