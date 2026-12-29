# 3D Models & CAD (`model/`)

Mechanical reference assets, scans, and parametric CAD for modifying the WowWee Robosapien v1 (Samsung Galaxy A53 5G mount, foot battery trays, and charging dock).

## Directory Layout

- `reference/`: Third-party reference STLs/meshes downloaded for visual or dimensional comparison (keep attribution and licence notes alongside any file).
- `scans/`: Raw or decimated photogrammetry / 3D scan meshes of the unboxed robot (raw bulky dumps are gitignored; commit cleaned low-poly reference meshes if needed).
- `cad/`: Onshape Free workflow, canonical Variable Studio parameters (`variables.json`), and exported neutral `.step` snapshots. See [cad/README.md](cad/README.md).
- `exports/`: Ready-to-slice `.3mf` / `.stl` print exports from Onshape.
- `measurements.md`: Ground-truth caliper dimensions and mass budget from the physical robot.

## Existing Public Robosapien 3D Models (Surveyed 2026-12-29)

**Bottom line**: There is **no free, dimensionally accurate full-chassis CAD/STEP model or 3D scan** of the OEM WowWee Robosapien v1 shell publicly available. Existing models fall into three buckets:

### 1. Useful OEM-Fit Printable Parts (Free)

These are built to fit real Robosapien v1 hardware and are useful dimensional starting points:

| Model | Platform | Format | Why It Is Useful | Link |
|---|---|---|---|---|
| Battery Cover for WowWee Robosapien Robot Foot | Printables (`90893`) | STL | Real v1 foot D-cell battery bay geometry; good base for custom 2S battery trays and dock contact covers | https://www.printables.com/model/90893-battery-cover-for-wowwee-robosapien-robot-foot |
| Robosapien Internet of Things Backpack (`aschnore`) | Thingiverse (`4924866`) | STL | Back-mounted electronics/battery pack sized for a real Robosapien torso | https://www.thingiverse.com/thing:4924866 |

### 2. Free Full-Body Artistic / Fan Meshes (Not Dimensionally Accurate)

Good for rough visual mockups and proportions only. Do **not** design tight screw mounts or battery trays from these without caliper checks:

| Model | Platform | Notes | Link |
|---|---|---|---|
| Robosapien by `joshpurple` | Sketchfab | Free Maya 2023 full-body mesh, high-poly, unscaled, no UVs | https://sketchfab.com/3d-models/robosapien-11d9c5e101674a519d752983c28b10f1 |
| Robosapien by `kmhasan` | Thingiverse (`452924`) | Simplified Robosapien-like robot made for animation demos | https://www.thingiverse.com/thing:452924 |
| Robosapien Reboot / Cody The Robosapien (`RedRanger024`) | Thingiverse (`6167203`) / MakerWorld (`2863859`) | Fan-designed printable figure inspired by WowWee, not OEM shell CAD | https://www.thingiverse.com/thing:6167203 |

### 3. Paid CGI / Rendering Models (Mesh-Only, Not Engineering CAD)

Polygon meshes aimed at animation and rendering rather than mechanical tolerances:

- CGTrader (`robosapien-robot`): MAX / OBJ / 3DS / FBX / C4D / MA — https://www.cgtrader.com/3d-models/character/sci-fi-character/robosapien-robot
- TurboSquid (`624780`, `912759`): Paid CGI Robosapien meshes — https://www.turbosquid.com/3d-models/3d-robosapien-robot-toy-model/624780
- 3DExport (`639289`): OBJ / STL / FBX / BLEND — https://3dexport.com/3d-model-robosapien-robot-toy-639289
- Free3D (`3061`): `$20`, `.max` format — https://free3d.com/3d-model/robot-robosapien-3061.html

## Recommended Modelling Approach

Do not waste time hand-modelling every cosmetic curve of the 2004 shell:

1. **Measure the real interfaces first**: Record torso mounting screws, chest/back width, neck post dimensions, and foot battery bay interiors in `model/measurements.md`.
2. **Capture the torso envelope via photogrammetry** (using the Galaxy A53 camera + Kiri Engine, Polycam, or local Meshroom) with a ruler in frame for scale, then decimate and import into FreeCAD/Fusion purely as a visual clearance guide.
3. **Model only the functional brackets parametrically** (`model/cad/`):
   - Samsung Galaxy A53 5G cradle (`159.6 × 74.8 × 8.1 mm`, plus clearance for camera bump, side buttons, speakers, and right-angle USB-C plug)
   - Foot battery pack / ballast insert and bottom contact cover
   - Low-profile floor docking chute and AprilTag backplate
