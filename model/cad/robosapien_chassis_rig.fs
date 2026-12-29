FeatureScript 3149;
import(path : "onshape/std/common.fs", version : "3149.0");

/**
 * Robosapien v1 — Parametric Full-Chassis Kinematic Keep-Out & Reference Rig
 *
 * Synced to Onshape Document 94f3f5221a9bf8c89b74fa8d / Workspace 34b4fdd4b39ee93d6a03237c
 * Feature Studio: "Robosapien v1 Chassis Rig" (eid: 8c8b5d4af47b952750b41654)
 *
 * Functional engineering rig aligned to the Robosapien A53 Chest Cradle frame:
 *   X: Robot Left (-X) / Robot Right (+X), centred at 0
 *   Y: Back (-Y) -> Front (+Y); chestFrontY defaults to -12.8 mm (cradle back mount plane)
 *   Z: Floor (-Z) -> Top (+Z); waistTopZ defaults to -8.0 mm (just below phone pocket bottom)
 *
 * Uses [PHOTO_EST] / [REF] starting dimensions from model/measurements.md.
 * Update parameters with [BENCH] digital caliper measurements once tools arrive.
 */

const CHEST_Y_BOUNDS = { (millimeter) : [-60, -12.8, 40] } as LengthBoundSpec;
const WAIST_Z_BOUNDS = { (millimeter) : [-80, -8.0, 40] } as LengthBoundSpec;
const TORSO_W_BOUNDS = { (millimeter) : [100, 144.0, 200] } as LengthBoundSpec;
const TORSO_D_BOUNDS = { (millimeter) : [45, 74.0, 120] } as LengthBoundSpec;
const TORSO_H_BOUNDS = { (millimeter) : [110, 152.0, 210] } as LengthBoundSpec;
const SHOULDER_SPAN_BOUNDS = { (millimeter) : [180, 236.0, 300] } as LengthBoundSpec;
const LEG_H_BOUNDS = { (millimeter) : [100, 155.0, 230] } as LengthBoundSpec;
const FOOT_L_BOUNDS = { (millimeter) : [120, 168.0, 210] } as LengthBoundSpec;
const FOOT_W_BOUNDS = { (millimeter) : [45, 72.0, 110] } as LengthBoundSpec;
const FOOT_H_BOUNDS = { (millimeter) : [25, 38.0, 65] } as LengthBoundSpec;
const STANCE_GAP_BOUNDS = { (millimeter) : [10, 34.0, 90] } as LengthBoundSpec;
const ARM_RAISE_BOUNDS = { (degree) : [-30, 15, 135] } as AngleBoundSpec;
const ARM_SWEEP_BOUNDS = { (degree) : [-35, 0, 55] } as AngleBoundSpec;

annotation { "Feature Type Name" : "Robosapien v1 Chassis Rig" }
export const robosapienChassisRig = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Chest front plane Y (matches cradle)" }
        isLength(definition.chestFrontY, CHEST_Y_BOUNDS);

        annotation { "Name" : "Waist top plane Z" }
        isLength(definition.waistTopZ, WAIST_Z_BOUNDS);

        annotation { "Name" : "Torso chest width [PHOTO_EST 144 mm]" }
        isLength(definition.torsoWidth, TORSO_W_BOUNDS);

        annotation { "Name" : "Torso depth [TBD 74 mm]" }
        isLength(definition.torsoDepth, TORSO_D_BOUNDS);

        annotation { "Name" : "Torso height (waist to shoulder top) [TBD 152 mm]" }
        isLength(definition.torsoHeight, TORSO_H_BOUNDS);

        annotation { "Name" : "Outer shoulder cap span [PHOTO_EST 236 mm]" }
        isLength(definition.shoulderSpan, SHOULDER_SPAN_BOUNDS);

        annotation { "Name" : "Leg height (floor to waist) [TBD 155 mm]" }
        isLength(definition.legHeight, LEG_H_BOUNDS);

        annotation { "Name" : "Foot outer length [PHOTO_EST 168 mm]" }
        isLength(definition.footLength, FOOT_L_BOUNDS);

        annotation { "Name" : "Foot outer width [TBD 72 mm]" }
        isLength(definition.footWidth, FOOT_W_BOUNDS);

        annotation { "Name" : "Foot shell height [TBD 38 mm]" }
        isLength(definition.footHeight, FOOT_H_BOUNDS);

        annotation { "Name" : "Inner gap between feet [TBD 34 mm]" }
        isLength(definition.footInnerGap, STANCE_GAP_BOUNDS);

        annotation { "Name" : "Left arm raise angle" }
        isAngle(definition.leftArmRaise, ARM_RAISE_BOUNDS);

        annotation { "Name" : "Right arm raise angle" }
        isAngle(definition.rightArmRaise, ARM_RAISE_BOUNDS);

        annotation { "Name" : "Arm inward sweep angle (+ swings toward chest)" }
        isAngle(definition.armInwardSweep, ARM_SWEEP_BOUNDS);

        annotation { "Name" : "Show internal 2x D-cell foot ballast bays", "Default" : true }
        definition.showBatteryBays is boolean;

        annotation { "Name" : "Show stock head ghost (removed in headless build)", "Default" : false }
        definition.showStockHead is boolean;

        annotation { "Name" : "Show floor reference slab", "Default" : true }
        definition.showFloor is boolean;
    }
    {
        const yFront = definition.chestFrontY;
        const tW = definition.torsoWidth;
        const tD = definition.torsoDepth;
        const tH = definition.torsoHeight;
        const yBack = yFront - tD;
        const yMid = (yFront + yBack) / 2;
        const zWaist = definition.waistTopZ;
        const zFloor = zWaist - definition.legHeight;
        const fL = definition.footLength;
        const fW = definition.footWidth;
        const fH = definition.footHeight;
        const footCenterX = definition.footInnerGap / 2 + fW / 2;

        // 1. TORSO SHELL (Yellow/black Robosapien upper chassis)
        fCuboid(context, id + "torsoMain", {
            "corner1" : vector(-tW / 2, yBack, zWaist),
            "corner2" : vector(tW / 2, yFront, zWaist + tH)
        });
        const torsoBody = qCreatedBy(id + "torsoMain", EntityType.BODY);

        // Tapered lower waist collar connecting torso to pelvis
        fCuboid(context, id + "waistPivot", {
            "corner1" : vector(-tW * 0.34, yMid - tD * 0.34, zWaist - 24 * millimeter),
            "corner2" : vector(tW * 0.34, yMid + tD * 0.34, zWaist + 2 * millimeter)
        });
        opBoolean(context, id + "unionTorsoWaist", {
            "tools" : qUnion([torsoBody, qCreatedBy(id + "waistPivot", EntityType.BODY)]),
            "operationType" : BooleanOperationType.UNION
        });

        try silent
        {
            opFillet(context, id + "torsoFillet", {
                "entities" : qParallelEdges(qOwnedByBody(torsoBody, EntityType.EDGE), vector(0, 0, 1)),
                "radius" : 12 * millimeter
            });
        }

        setProperty(context, {
            "entities" : torsoBody,
            "propertyType" : PropertyType.NAME,
            "value" : "RS: Torso & Waist Rig [PHOTO_EST]"
        });
        setProperty(context, {
            "entities" : torsoBody,
            "propertyType" : PropertyType.APPEARANCE,
            "value" : color(0.92, 0.78, 0.16, 0.82)
        });

        // 2. PELVIS + LEGS + FEET
        const pelvisTopZ = zWaist - 24 * millimeter;
        const pelvisBotZ = pelvisTopZ - 34 * millimeter;
        fCuboid(context, id + "pelvis", {
            "corner1" : vector(-(footCenterX + 18 * millimeter), yMid - 28 * millimeter, pelvisBotZ),
            "corner2" : vector(footCenterX + 18 * millimeter, yMid + 28 * millimeter, pelvisTopZ)
        });
        const lowerBody = qCreatedBy(id + "pelvis", EntityType.BODY);

        var legParts = [lowerBody];
        const sides = [-1, 1];
        for (var s = 0; s < 2; s += 1)
        {
            const sign = sides[s];
            const tag = sign < 0 ? "L" : "R";
            const cx = sign * footCenterX;

            // Leg column (hip to ankle)
            const legId = id + ("leg_" ~ tag);
            fCuboid(context, legId, {
                "corner1" : vector(cx - 19 * millimeter, yMid - 22 * millimeter, zFloor + fH - 4 * millimeter),
                "corner2" : vector(cx + 19 * millimeter, yMid + 22 * millimeter, pelvisBotZ + 4 * millimeter)
            });
            legParts = append(legParts, qCreatedBy(legId, EntityType.BODY));
        }

        opBoolean(context, id + "unionLower", {
            "tools" : qUnion(legParts),
            "operationType" : BooleanOperationType.UNION
        });
        setProperty(context, {
            "entities" : lowerBody,
            "propertyType" : PropertyType.NAME,
            "value" : "RS: Pelvis & Legs Rig [TBD]"
        });
        setProperty(context, {
            "entities" : lowerBody,
            "propertyType" : PropertyType.APPEARANCE,
            "value" : color(0.18, 0.19, 0.22, 0.90)
        });

        // Feet (separate left & right bodies for dock/ballast clearance checks)
        const footYBack = yMid - fL * 0.42;
        const footYFront = yMid + fL * 0.58;
        for (var f = 0; f < 2; f += 1)
        {
            const sign = sides[f];
            const tag = sign < 0 ? "Left" : "Right";
            const cx = sign * footCenterX;
            const footId = id + ("foot_" ~ tag);

            fCuboid(context, footId, {
                "corner1" : vector(cx - fW / 2, footYBack, zFloor),
                "corner2" : vector(cx + fW / 2, footYFront, zFloor + fH)
            });
            const footBody = qCreatedBy(footId, EntityType.BODY);
            try silent
            {
                opFillet(context, id + ("footFillet_" ~ tag), {
                    "entities" : qParallelEdges(qOwnedByBody(footBody, EntityType.EDGE), vector(0, 0, 1)),
                    "radius" : 14 * millimeter
                });
            }

            setProperty(context, {
                "entities" : footBody,
                "propertyType" : PropertyType.NAME,
                "value" : "RS: " ~ tag ~ " Foot Shell [PHOTO_EST 168mm]"
            });
            setProperty(context, {
                "entities" : footBody,
                "propertyType" : PropertyType.APPEARANCE,
                "value" : color(0.92, 0.78, 0.16, 0.65)
            });

            // Internal 2x D-cell battery bay reference (each D-cell = 34.2 mm dia x 61.5 mm long)
            if (definition.showBatteryBays)
            {
                const cellCenterZ = zFloor + 19 * millimeter;
                const bayId = id + ("dcells_" ~ tag);
                fCylinder(context, bayId, {
                    "bottomCenter" : vector(cx, yMid - 58 * millimeter, cellCenterZ),
                    "topCenter" : vector(cx, yMid + 65 * millimeter, cellCenterZ),
                    "radius" : 17.1 * millimeter
                });
                const bayBody = qCreatedBy(bayId, EntityType.BODY);
                setProperty(context, {
                    "entities" : bayBody,
                    "propertyType" : PropertyType.NAME,
                    "value" : "REF: " ~ tag ~ " Foot 2x D-Cell Volume"
                });
                setProperty(context, {
                    "entities" : bayBody,
                    "propertyType" : PropertyType.APPEARANCE,
                    "value" : color(0.85, 0.22, 0.22, 0.75)
                });
            }
        }

        // 3. SHOULDERS + ARTICULATED ARMS (live pose angles for collision checks against A53 cradle!)
        const shoulderZ = zWaist + tH - 24 * millimeter;
        const shOuterHalf = definition.shoulderSpan / 2;
        const armCenterXDist = max(tW / 2 + 24 * millimeter, shOuterHalf - 20 * millimeter);
        const upperArmL = 95 * millimeter;
        const foreArmL = 105 * millimeter;

        for (var a = 0; a < 2; a += 1)
        {
            const sign = sides[a];
            const tag = sign < 0 ? "Left" : "Right";
            const raiseAngle = sign < 0 ? definition.leftArmRaise : definition.rightArmRaise;
            const shX = sign * armCenterXDist;

            // Shoulder joint hub
            const shId = id + ("shoulder_" ~ tag);
            fCylinder(context, shId, {
                "bottomCenter" : vector(sign * (tW / 2 - 4 * millimeter), yMid, shoulderZ),
                "topCenter" : vector(sign * shOuterHalf, yMid, shoulderZ),
                "radius" : 24 * millimeter
            });
            const armBody = qCreatedBy(shId, EntityType.BODY);

            // Upper arm hanging down (-Z)
            const uaId = id + ("upperArm_" ~ tag);
            fCuboid(context, uaId, {
                "corner1" : vector(shX - 16 * millimeter, yMid - 17 * millimeter, shoulderZ - upperArmL),
                "corner2" : vector(shX + 16 * millimeter, yMid + 17 * millimeter, shoulderZ)
            });

            // Forearm angled slightly forward (+Y) from elbow like stock Robosapien stance
            const elbowZ = shoulderZ - upperArmL;
            const faId = id + ("foreArm_" ~ tag);
            fCuboid(context, faId, {
                "corner1" : vector(shX - 15 * millimeter, yMid - 14 * millimeter, elbowZ - 26 * millimeter),
                "corner2" : vector(shX + 15 * millimeter, yMid + foreArmL, elbowZ + 8 * millimeter)
            });

            // Pincer hand / claw envelope at wrist tip
            const handId = id + ("hand_" ~ tag);
            fCuboid(context, handId, {
                "corner1" : vector(shX - 19 * millimeter, yMid + foreArmL - 4 * millimeter, elbowZ - 32 * millimeter),
                "corner2" : vector(shX + 19 * millimeter, yMid + foreArmL + 42 * millimeter, elbowZ + 14 * millimeter)
            });

            opBoolean(context, id + ("unionArm_" ~ tag), {
                "tools" : qUnion([
                    armBody,
                    qCreatedBy(uaId, EntityType.BODY),
                    qCreatedBy(faId, EntityType.BODY),
                    qCreatedBy(handId, EntityType.BODY)
                ]),
                "operationType" : BooleanOperationType.UNION
            });

            // Apply live shoulder raise (about X axis) and inward sweep (about Z axis)
            const pivotPt = vector(shX, yMid, shoulderZ);
            const raiseT = rotationAround(line(pivotPt, vector(-1, 0, 0)), raiseAngle);
            const sweepAxis = vector(0, 0, -sign);
            const sweepT = rotationAround(line(pivotPt, sweepAxis), definition.armInwardSweep);

            opTransform(context, id + ("poseArm_" ~ tag), {
                "bodies" : armBody,
                "transform" : sweepT * raiseT
            });

            setProperty(context, {
                "entities" : armBody,
                "propertyType" : PropertyType.NAME,
                "value" : "RS: " ~ tag ~ " Arm & Hand Sweep Rig"
            });
            setProperty(context, {
                "entities" : armBody,
                "propertyType" : PropertyType.APPEARANCE,
                "value" : color(0.20, 0.22, 0.26, 0.88)
            });
        }

        // 4. OPTIONAL STOCK HEAD GHOST (for height & CoG comparison vs headless build)
        if (definition.showStockHead)
        {
            const headBaseZ = zWaist + tH;
            fCuboid(context, id + "ghostHead", {
                "corner1" : vector(-32 * millimeter, yMid - 28 * millimeter, headBaseZ),
                "corner2" : vector(32 * millimeter, yMid + 30 * millimeter, headBaseZ + 52 * millimeter)
            });
            const headBody = qCreatedBy(id + "ghostHead", EntityType.BODY);
            try silent
            {
                opFillet(context, id + "ghostHeadFillet", {
                    "entities" : qOwnedByBody(headBody, EntityType.EDGE),
                    "radius" : 10 * millimeter
                });
            }
            setProperty(context, {
                "entities" : headBody,
                "propertyType" : PropertyType.NAME,
                "value" : "GHOST: Removed Stock Head"
            });
            setProperty(context, {
                "entities" : headBody,
                "propertyType" : PropertyType.APPEARANCE,
                "value" : color(0.65, 0.68, 0.72, 0.28)
            });
        }

        // 5. FLOOR REFERENCE SLAB (useful for stance & Phase 4 dock lip clearance)
        if (definition.showFloor)
        {
            fCuboid(context, id + "floorSlab", {
                "corner1" : vector(-160 * millimeter, yMid - 120 * millimeter, zFloor - 4 * millimeter),
                "corner2" : vector(160 * millimeter, yMid + 140 * millimeter, zFloor)
            });
            const floorBody = qCreatedBy(id + "floorSlab", EntityType.BODY);
            setProperty(context, {
                "entities" : floorBody,
                "propertyType" : PropertyType.NAME,
                "value" : "REF: Floor Plane"
            });
            setProperty(context, {
                "entities" : floorBody,
                "propertyType" : PropertyType.APPEARANCE,
                "value" : color(0.55, 0.58, 0.62, 0.22)
            });
        }
    },
    {
        chestFrontY : -12.8 * millimeter,
        waistTopZ : -8.0 * millimeter,
        torsoWidth : 144.0 * millimeter,
        torsoDepth : 74.0 * millimeter,
        torsoHeight : 152.0 * millimeter,
        shoulderSpan : 236.0 * millimeter,
        legHeight : 155.0 * millimeter,
        footLength : 168.0 * millimeter,
        footWidth : 72.0 * millimeter,
        footHeight : 38.0 * millimeter,
        footInnerGap : 34.0 * millimeter,
        leftArmRaise : 15 * degree,
        rightArmRaise : 15 * degree,
        armInwardSweep : 0 * degree,
        showBatteryBays : true,
        showStockHead : false,
        showFloor : true
    });
