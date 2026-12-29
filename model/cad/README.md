# Onshape CAD Workflow (`model/cad/`)

**Primary CAD tool**: **Onshape (Free Plan)** — cloud-native parametric CAD running directly in Brave on Linux. Every document on the Free Plan is public, which matches this public open-source repository.

- Sign up / sign in: https://www.onshape.com/en/sign-up / https://cad.onshape.com/signin
- Onshape Document URL: https://cad.onshape.com/documents/94f3f5221a9bf8c89b74fa8d/w/34b4fdd4b39ee93d6a03237c/e/c07f1b72be769ef00edefe6f
  - Document ID (`did`): `94f3f5221a9bf8c89b74fa8d`
  - Workspace ID (`wid`): `34b4fdd4b39ee93d6a03237c`
  - Initial Part Studio (`eid`): `c07f1b72be769ef00edefe6f`
  - Feature Studio **`Robosapien A53 Chest Cradle`** (`eid`): `dddfdeb77d3088bfaed0d49f` (mirrored in [`robosapien_a53_cradle.fs`](robosapien_a53_cradle.fs))

## Architecture Evolution: Headless + 3D-Printed Replacement Front Shell

Instead of strapping a cradle outside the stock curved chest shell, removing the stock head (which only houses the IR receiver we are bypassing) and replacing or recessing the front torso panel gives major mechanical wins:

- **Lower, tighter centre of gravity**: Drops dead mass from the top of the robot and recesses the `189 g` Galaxy A53 closer to the torso's vertical axis, reducing forward pitch torque during walking.
- **Zero head-collar vertical conflict**: Removes the `159.6 mm` collar-to-waist squeeze and lets the USB-C charging cable route straight inside the torso cavity.
- **Cleaner `IR-OUT` tap**: Unplugging the stock head IR sensor eliminates any line contention with the ESP32-C3 SuperMini.
- **Non-negotiable teardown check first**: The stock front torso clamshell may clamp the shoulder gearboxes, waist motor mount, and rear-shell screw bosses. Open the back shell and caliper-measure every structural boss and shoulder saddle before designing the full bolt-on replacement shell.

## Document Tab Structure (Create Inside One Onshape Document)

Keep all geometry in a single Onshape document named **`Robosapien-v1-Modernisation`** with these tabs:

| Tab Name | Tab Type | Purpose |
|---|---|---|
| `00_Variables` | **Variable Studio** | Single source of truth for every dimension from `variables.json` (`#phone_h`, `#phone_w`, `#cradle_wall`, `#clear_xy`, etc.). Enable **Automatically insert into Part Studios and Assemblies**. |
| `01_Reference_Envelopes` | Part Studio | Simple keep-out solids only: Galaxy A53 5G dummy (`159.6 × 74.8 × 8.1 mm` + USB-C plug & cable bend keep-out), provisional torso chest/collar/waist prism, moving arm & cable sweep keep-out zones, ESP32-C3 SuperMini (`22.5 × 18 × 5 mm`) keep-out. |
| `02_A53_Chest_Cradle` | Part Studio | Parametric portrait chest cradle derived from `00_Variables`, with rear main + 123° ultra-wide camera cutout, side button/speaker relief, right-angle USB-C channel, and strain-relief tie points. |
| `03_Foot_Battery_Tray` | Part Studio | Phase 3 custom 2S pack + ballast insert and bottom dock-contact cover (importing Printables `90893` foot cover STL as a visual reference only, verified against caliper measurements). |
| `04_Charging_Dock` | Part Studio | Phase 4 low-profile self-centring foot docking chute, isolated left (`+`) / right (`-`) brass contact pads, and AprilTag backplate. |
| `99_Top_Assembly` | Assembly | Mates reference envelopes against printable parts so interference checks run before every 3D print. |

## First Build Sequence (Before Printing Tight Tolerances)

1. **Create `00_Variables`** and enter the initial values from [`variables.json`](variables.json) (all `[REF]` and `[PHOTO_EST]` values clearly flagged).
2. **Build `01_Reference_Envelopes`** first — model the phone + camera bump + bottom right-angle USB-C bend radius (`>= 20 mm` placeholder until measured) and a provisional torso/waist/collar block.
3. **Update `00_Variables` with caliper `[BENCH]` measurements** once the PiShop 150 mm calipers arrive and the physical cardboard/weight dummy test passes.
4. **Design `02_A53_Chest_Cradle`** referencing only `#variables` so tweaking tolerances (`#clear_xy = 0.4 mm` for PETG/PLA) rebuilds cleanly.

## Git & Export Discipline

Because Onshape stores native CAD in the cloud:

1. Create a named **Onshape Version** (`v0.1-chest-envelope`, `v0.2-cradle-fit-test`, etc.) at every milestone.
2. Export neutral **`STEP` (AP214/AP242)** snapshots to `model/cad/` and ready-to-slice **`3MF`** (or **`STL`**) files to `model/exports/`.
3. Record the Onshape Version name in the commit message when committing exports.
