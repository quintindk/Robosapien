# Automatic Recharging and Docking

## The Kinematic Constraint

The stock Robosapien v1 walks by open-loop bipedal shuffling. It has no wheel encoders, no odometry, and its step length and turn angle vary with floor friction and battery voltage.

That dictates two hard design rules for automatic recharging:
1. **Closed-loop guidance must come from the Android phone's camera and IMU**, not dead-reckoning step counts.
2. **The dock must tolerate sloppy final positioning** (several centimetres of lateral error and ±15° yaw error).

## Docking Strategy

### 1. Visual Homing (Android Brain)

- Mount a high-contrast **AprilTag (tag36h11)** fiducial marker on the backplate of the charging dock at camera height.
- Use the Samsung Galaxy A53 5G's **12 MP 123° ultra-wide rear camera** (or 32 MP front camera depending on phone orientation) so the marker stays in frame even at close range and during the robot's side-to-side walking sway.
- OpenCV `aruco` / `apriltag` estimates lateral offset (`x`), distance (`z`), and yaw relative to the dock in real time.
- Command mapping using discrete stock steps (`protocol/commands.json`):
  - Far approach: `MOVE_WalkForward` (`0x86`) + `MOVE_Stop` (`0x8E`), steering with `MOVE_LeftTurnStep` (`0xA8`) / `MOVE_RightTurnStep` (`0xA0`).
  - Final alignment: Single steps (`MOVE_ForwardStep` `0xA6`, `MOVE_BackwardStep` `0xA7`, turn steps) to enter the guide chute cleanly.

### 2. Mechanical Alignment (Wide Funnel Chute)

- Build a low-profile floor dock with angled **guide rails / V-funnel** that mechanically centre the Robosapien's feet as it shuffles forward.
- Include a mechanical **backstop / toe stop** so the robot cannot overshoot the charging zone.
- Avoid steep ramps; the stock Robosapien gait struggles with sudden vertical lips greater than a few millimetres.

### 3. Electrical Charging Interface

Two viable contact styles to prototype once the foot bays are measured:

- **Option 1 (Preferred for low-tolerance alignment): Wide Brass/Copper Floor Contact Plates + Spring-Loaded Foot Brushes/Pogo Pins**
  - Left foot = `+V_charge`, Right foot = `GND` (or split isolated heel/toe contacts on one foot with wide dock pads).
  - Splitting `+` and `GND` across **left foot vs right foot** makes shorting the dock rails physically almost impossible during normal walking, and gives huge landing pads (~60×80 mm each).
  - Add a **Schottky ideal diode / reverse-polarity MOSFET** on the robot side and **current-limited / smart-enable power** on the dock side (dock only energises charging voltage once contact resistance or a Hall/magnetic switch confirms the robot is seated).
- **Option 2: Magnetic Breakaway Pogo Connector on the Back/Heel**
  - Simpler to wire, requires tighter yaw alignment into the dock funnel, and needs a clean breakaway angle so `MOVE_WalkBackward` detaches reliably without pulling the dock across the floor.

## Docking State Machine

```text
IDLE / PLAY
   │ (ESP32 ADC reports V_pack < threshold OR A53 battery < 25%)
   ▼
SEEK_DOCK          Rotate in place (turn steps) until AprilTag is detected
   │
   ▼
APPROACH_DOCK      Closed-loop steer + forward steps toward dock funnel
   │
   ▼
SEAT_ON_CONTACTS   Forward single steps until ESP32 detects V_dock present
   │
   ▼
CHARGING           Send CONTROL_Sleep (0xA3), monitor V_pack + A53 charge %
   │ (Pack full AND A53 >= 85% AND wake requested)
   ▼
UNDOCK             Send CONTROL_WakeUp (0xB1), step backward clear of funnel
```

## Safety Requirements

- Dock contacts must be **current-limited** and ideally **de-energised when unoccupied** so bare floor plates cannot short on metal objects or pets.
- Robot input must have **reverse-polarity protection** and a **fuse** close to the foot battery pack.
- Timeout every docking phase so a lost AprilTag or stalled gait stops cleanly (`MOVE_Stop` + alert) instead of walking into a wall indefinitely.
