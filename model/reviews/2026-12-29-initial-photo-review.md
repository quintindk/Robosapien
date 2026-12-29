# Initial Photo Review & Mechanical Integration Assessment (2026-12-29)

Review of seven reference photos (`~/Pictures/20261220_*.heic`) taken alongside a 300 mm Faber-Castell ruler to kick off 3D modelling and hardware integration.

## Primary Recommendation

- **First physical trial**: **Low, centred portrait chest mount** with the rear camera facing forward.
- Test with a **cardboard footprint template** and then a **weighted dummy (`~189 g`)** while keeping stock D-cells in the feet before fitting the real handset or designing final clips/brackets.
- These seven photos support a rough clearance mockup only, **not** a printable cradle or battery tray.

## Photo-by-Photo Inventory & Scale Audit

All dimensions are in millimetres, read from the ruler's graduations (not its plastic ends). Any surface elevated above the desk plane is magnified by parallax relative to the flat ruler.

| Photo (`20261220_*`) | Subject & Usable Evidence | Provenance |
|---|---|---|
| `064658` | Standing front 3/4 view, both arms overhead. Shows loose black external arm wiring loops hanging beside the chest and outside the elbows. Rigid-shell checks alone will miss these snag points. No ruler. | Visual only |
| `073047` | Face-up frontal flat-lay beside ruler. Apparent projected widths: outer shoulder caps `~230–245 mm`, yellow chest near arm-wire exits `~140–150 mm`, head `~60–70 mm`. Raised curved shells are magnified relative to the desk ruler; none of these is free width between moving arms. | `[PHOTO_EST]` (parallax) |
| `073112` | Overhead view of standing robot. Shows head between shoulders, forward-projecting hands, and outward wire loops. Ruler sits at foot level far below the shoulders; do not derive torso depth or clearance from it. | Visual only |
| `073231` | Phone face-up beside ruler. Ends project to `~17 mm` and `~178 mm` (`~161 mm` long, `~75–80 mm` wide). Best near-coplanar size check in the set; consistent with Samsung Galaxy A53 5G reference (`159.6 × 74.8 mm`), though exact model and case dimensions still require confirmation. | `[PHOTO_EST]` (near-coplanar) |
| `073245` | Handheld top-edge view of phone showing rear camera protrusion. Phone is held above the desk and tilted; no valid body thickness or camera-bump height can be derived from the ruler. | Visual only |
| `073442` | Black rectangular battery/power pack flat on desk beside ruler. Ends project to `~18 mm` and `~130 mm`: provisional plan placeholder `~112 × 70 mm`. Pack top sits above ruler plane; thickness, mass, rating label, ports, and UPS/auto-shutoff behaviour are unknown. | `[PHOTO_EST]` (plan only) |
| `073452` | Single foot from above and slightly oblique. Heel-to-toe outer shell spans `~165–170 mm` on the desk scale (excluding loose black strip). Says nothing about internal D-cell bay opening, ribs, depth, or lid closure. | `[PHOTO_EST]` (outer shell only) |

## Candidate Mounting & Power Assessments

| Option | Assessment & Go/No-Go Test |
|---|---|
| **Portrait chest mount (first trial)** | Exposes only `~75 mm` width between the arms and loose wire loops, keeping mass tight to the torso. **Reject if**: phone, right-angle USB-C plug, or cable fouls the moving waist joint or head collar through full motion, or if a hand, cable loop, or cradle lip clips the camera view. |
| **Landscape chest mount** | Cuts vertical height to `~75 mm`, but pushes `~160 mm` across a chest that only projects `~140–150 mm` near the wire exits. Both 180° rotations swap the camera island and USB-C plug into opposite arm/wire paths. |
| **Backpack / head mount** | A low portrait backpack is a mechanical fallback, but a flush rear camera looks behind the robot and facing it forward puts the torso in the way. Raising the lens hurts stability. A head mount places `189 g` at the worst possible centre-of-gravity height and matches the head width on its short edge. Do not start there. |
| **Photographed black pack (`~112 × 70 mm`)** | Shorter than the `~165–170 mm` foot exterior, which does not prove it fits through the foot battery door, clears D-cell ribs, or lets the lid close. Putting a single pack in one foot also unbalances left/right gait mass. Do not remove stock D-cells until the pack's specs, mass, and pass-through behaviour are verified. |

## Camera Field-of-View Check

- Test both the **main (81°)** and **ultra-wide (123°)** live camera previews at the planned nearest and farthest dock approach distances with arms down, forward, and overhead. The 123° ultra-wide easily clips corners on cradle bezels, arms, or black cable loops even when the lens looks clear.

## Next CAD Milestone

Once the first bench measurements and missing square-on photos are captured (see `model/measurements.md`), build one parametric **clearance assembly** (`model/cad/`) containing:
- Simple envelope solids for torso, head, waist pivot, and feet
- Switchable portrait/landscape phone block with separate USB-C plug, cable bend, and camera FoV keep-outs
- Swept keep-out volumes for arms and loose black wiring loops
- Provisional `112 × 70 × [TBD] mm` battery pack block
- Explicit provenance tags (`REF`, `PHOTO_EST`, `BENCH`) on every dimension

Leave shell-mating curves, screw bosses, clips, battery trays, and dock contacts until digital caliper measurements are in hand.
