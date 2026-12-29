FeatureScript 3149;
import(path : "onshape/std/common.fs", version : "3149.0");

/**
 * Robosapien v1 — Samsung Galaxy A53 5G Parametric Portrait Cradle & Reference Envelopes
 *
 * Synced to Onshape Document 94f3f5221a9bf8c89b74fa8d / Workspace 34b4fdd4b39ee93d6a03237c
 * Feature Studio: "Robosapien A53 Chest Cradle" (eid: dddfdeb77d3088bfaed0d49f)
 *
 * Orientation: PORTRAIT, 6.5" AMOLED SCREEN FACING FORWARD (+Y) for animated robot face/UI
 *              + 32 MP front selfie camera facing forward (+Y).
 *              Planned for headless Robosapien with 3D-printed replacement front chest fascia.
 *
 * Coordinate convention (standing robot, viewed from front):
 *   X: Robot Left (-X) / Robot Right (+X), centred at 0
 *      (Power & Volume buttons sit on +X right edge when screen faces +Y)
 *   Y: Torso/Chest (-Y) -> Forward (+Y, screen & front camera facing forward)
 *   Z: Waist (-Z) -> Top of Torso (+Z), Z = 0 at phone pocket bottom interior plane
 *
 * Defaults match model/cad/variables.json ([REF] / [PHOTO_EST] / [TBD]).
 * Update inputs with [BENCH] digital caliper values before printing final tight-fit parts.
 */

const PHONE_LENGTH_BOUNDS = { (millimeter) : [50, 159.6, 250] } as LengthBoundSpec;
const PHONE_WIDTH_BOUNDS = { (millimeter) : [40, 74.8, 150] } as LengthBoundSpec;
const PHONE_THICK_BOUNDS = { (millimeter) : [4, 8.1, 25] } as LengthBoundSpec;
const CORNER_R_BOUNDS = { (millimeter) : [0, 8.5, 25] } as LengthBoundSpec;
const CAM_BUMP_BOUNDS = { (millimeter) : [0, 2.2, 10] } as LengthBoundSpec;
const USBC_CLEAR_BOUNDS = { (millimeter) : [8, 16.0, 45] } as LengthBoundSpec;
const CLEAR_XY_BOUNDS = { (millimeter) : [0.1, 0.4, 3.0] } as LengthBoundSpec;
const WALL_BOUNDS = { (millimeter) : [1.6, 2.8, 8.0] } as LengthBoundSpec;
const LIP_BOUNDS = { (millimeter) : [1.0, 2.2, 10.0] } as LengthBoundSpec;
const STANDOFF_BOUNDS = { (millimeter) : [4.0, 10.0, 40.0] } as LengthBoundSpec;
const CHEST_W_BOUNDS = { (millimeter) : [80, 140.0, 260] } as LengthBoundSpec;
const CHEST_H_BOUNDS = { (millimeter) : [80, 150.0, 260] } as LengthBoundSpec;

annotation { "Feature Type Name" : "Robosapien A53 Chest Cradle" }
export const robosapienA53Cradle = defineFeature(function(context is Context, id is Id, definition is map)
    precondition
    {
        annotation { "Name" : "Phone height [REF 159.6 mm]" }
        isLength(definition.phoneHeight, PHONE_LENGTH_BOUNDS);

        annotation { "Name" : "Phone width [REF 74.8 mm]" }
        isLength(definition.phoneWidth, PHONE_WIDTH_BOUNDS);

        annotation { "Name" : "Phone thickness [REF 8.1 mm]" }
        isLength(definition.phoneThickness, PHONE_THICK_BOUNDS);

        annotation { "Name" : "Phone corner radius [TBD]" }
        isLength(definition.phoneCornerRadius, CORNER_R_BOUNDS);

        annotation { "Name" : "Rear camera island protrusion [TBD]" }
        isLength(definition.cameraBumpThickness, CAM_BUMP_BOUNDS);

        annotation { "Name" : "Bottom right-angle USB-C clearance [TBD]" }
        isLength(definition.usbcClearance, USBC_CLEAR_BOUNDS);

        annotation { "Name" : "Per-side print clearance" }
        isLength(definition.clearanceXY, CLEAR_XY_BOUNDS);

        annotation { "Name" : "Cradle wall thickness" }
        isLength(definition.wallThickness, WALL_BOUNDS);

        annotation { "Name" : "Front bezel rail width" }
        isLength(definition.frontLipWidth, LIP_BOUNDS);

        annotation { "Name" : "Rear mounting stand-off depth" }
        isLength(definition.mountStandoff, STANDOFF_BOUNDS);

        annotation { "Name" : "Include printable portrait cradle", "Default" : true }
        definition.buildCradle is boolean;

        annotation { "Name" : "Show phone + ESP32 reference envelopes", "Default" : true }
        definition.showPayloadRefs is boolean;

        annotation { "Name" : "Show provisional chest clearance prism", "Default" : true }
        definition.showChestRef is boolean;

        if (definition.showChestRef)
        {
            annotation { "Name" : "Provisional chest width [PHOTO_EST 140 mm]" }
            isLength(definition.chestWidthEst, CHEST_W_BOUNDS);

            annotation { "Name" : "Torso front height [TBD 150 mm]" }
            isLength(definition.collarToWaistEst, CHEST_H_BOUNDS);
        }
    }
    {
        const pH = definition.phoneHeight;
        const pW = definition.phoneWidth;
        const pT = definition.phoneThickness;
        const clr = definition.clearanceXY;
        const wall = definition.wallThickness;
        const lip = definition.frontLipWidth;
        const standoff = definition.mountStandoff;

        // Pocket interior dimensions
        const inW = pW + 2 * clr;
        const inT = pT + 2 * clr;
        const outW = inW + 2 * wall;
        const outH = pH * 0.92; // Top 8% open for easy slide-in and zero front-camera/earpiece obstruction
        const frontY = inT + wall;

        if (definition.buildCradle)
        {
            // 1. Main outer cradle block
            fCuboid(context, id + "cradleOuter", {
                "corner1" : vector(-outW / 2, -wall, -wall),
                "corner2" : vector(outW / 2, frontY, outH)
            });
            const cradleBody = qCreatedBy(id + "cradleOuter", EntityType.BODY);

            // 2. Lower rear mounting stand-off pad (sits below rear camera island pocket for clean clearance)
            const padW = min(outW - 8 * millimeter, 64 * millimeter);
            const padH = min(outH - 54 * millimeter, 92 * millimeter);
            const padZ0 = 16 * millimeter;
            fCuboid(context, id + "mountPad", {
                "corner1" : vector(-padW / 2, -(wall + standoff), padZ0),
                "corner2" : vector(padW / 2, 0 * millimeter, padZ0 + padH)
            });

            opBoolean(context, id + "unionPad", {
                "tools" : qUnion([cradleBody, qCreatedBy(id + "mountPad", EntityType.BODY)]),
                "operationType" : BooleanOperationType.UNION
            });

            // 3. Collect all subtraction tool bodies
            var cutTools = [];

            // 3a. Interior phone slip pocket (open at top +Z)
            fCuboid(context, id + "cutPocket", {
                "corner1" : vector(-inW / 2, 0 * millimeter, 0 * millimeter),
                "corner2" : vector(inW / 2, inT, outH + 5 * millimeter)
            });
            cutTools = append(cutTools, qCreatedBy(id + "cutPocket", EntityType.BODY));

            // 3b. Open front (+Y) AMOLED screen & 32 MP selfie camera window
            const winHalfW = max(inW / 2 - lip, 10 * millimeter);
            fCuboid(context, id + "cutFrontWindow", {
                "corner1" : vector(-winHalfW, inT - 1 * millimeter, lip),
                "corner2" : vector(winHalfW, frontY + 5 * millimeter, outH + 5 * millimeter)
            });
            cutTools = append(cutTools, qCreatedBy(id + "cutFrontWindow", EntityType.BODY));

            // 3c. Backplate rear-camera-island relief cutout (+X, +Z when screen faces +Y)
            // Lets the phone back sit flush against Y=0 without the rear camera bump kicking it forward
            fCuboid(context, id + "cutRearCamPocket", {
                "corner1" : vector(pW / 2 - 29 * millimeter, -wall - 2 * millimeter, pH - 44 * millimeter),
                "corner2" : vector(pW / 2 - 3 * millimeter, 1 * millimeter, outH + 5 * millimeter)
            });
            cutTools = append(cutTools, qCreatedBy(id + "cutRearCamPocket", EntityType.BODY));

            // 3d. Bottom USB-C plug & cable pass-through channel (centred, backplate intact behind Y=0)
            const usbcSlotW = 24 * millimeter;
            fCuboid(context, id + "cutUsbc", {
                "corner1" : vector(-usbcSlotW / 2, 0 * millimeter, -wall - 5 * millimeter),
                "corner2" : vector(usbcSlotW / 2, frontY + 5 * millimeter, 6 * millimeter)
            });
            cutTools = append(cutTools, qCreatedBy(id + "cutUsbc", EntityType.BODY));

            // 3e. Right-edge (+X) Power + Volume rocker window (screen faces +Y -> buttons sit on +X edge)
            fCuboid(context, id + "cutButtons", {
                "corner1" : vector(inW / 2 - 1 * millimeter, 0.5 * millimeter, pH * 0.52),
                "corner2" : vector(outW / 2 + 5 * millimeter, inT - 0.5 * millimeter, pH * 0.88)
            });
            cutTools = append(cutTools, qCreatedBy(id + "cutButtons", EntityType.BODY));

            // 3f. 4x M3 clearance mounting holes (40 x 52 mm pattern on rear mounting pad)
            const bx = min(padW / 2 - 8 * millimeter, 20 * millimeter);
            const bz = min(padH / 2 - 14 * millimeter, 26 * millimeter);
            const padMidZ = padZ0 + padH / 2;
            const holeOffsets = [
                vector(-bx, 0 * millimeter, padMidZ - bz),
                vector( bx, 0 * millimeter, padMidZ - bz),
                vector(-bx, 0 * millimeter, padMidZ + bz),
                vector( bx, 0 * millimeter, padMidZ + bz)
            ];
            for (var j = 0; j < size(holeOffsets); j += 1)
            {
                const hId = id + ("cutM3_" ~ j);
                const pt = holeOffsets[j];
                fCylinder(context, hId, {
                    "bottomCenter" : vector(pt[0], -(wall + standoff) - 5 * millimeter, pt[2]),
                    "topCenter" : vector(pt[0], 1 * millimeter, pt[2]),
                    "radius" : 1.7 * millimeter
                });
                cutTools = append(cutTools, qCreatedBy(hId, EntityType.BODY));
            }

            // 3g. Backplate thermal vent strictly inside the M3 bolt pattern (7 mm solid margin)
            const ventHalfW = max(bx - 7 * millimeter, 8 * millimeter);
            const ventHalfH = max(bz - 7 * millimeter, 10 * millimeter);
            fCuboid(context, id + "cutBackVent", {
                "corner1" : vector(-ventHalfW, -(wall + standoff) - 5 * millimeter, padMidZ - ventHalfH),
                "corner2" : vector(ventHalfW, 1 * millimeter, padMidZ + ventHalfH)
            });
            cutTools = append(cutTools, qCreatedBy(id + "cutBackVent", EntityType.BODY));

            // 3h. Two horizontal Velcro / zip-tie strap channels through rear stand-off (non-destructive trial mount)
            const strapZ = [padZ0 + 8 * millimeter, padZ0 + padH - 8 * millimeter];
            for (var i = 0; i < size(strapZ); i += 1)
            {
                const slotId = id + ("cutStrap" ~ i);
                fCuboid(context, slotId, {
                    "corner1" : vector(-padW / 2 - 5 * millimeter, -(wall + standoff) + 2.5 * millimeter, strapZ[i] - 3 * millimeter),
                    "corner2" : vector(padW / 2 + 5 * millimeter, -wall - 2.0 * millimeter, strapZ[i] + 3 * millimeter)
                });
                cutTools = append(cutTools, qCreatedBy(slotId, EntityType.BODY));
            }

            opBoolean(context, id + "subtractCuts", {
                "targets" : cradleBody,
                "tools" : qUnion(cutTools),
                "operationType" : BooleanOperationType.SUBTRACTION
            });

            setProperty(context, {
                "entities" : cradleBody,
                "propertyType" : PropertyType.NAME,
                "value" : "A53 Portrait Cradle (Screen Forward)"
            });
            setProperty(context, {
                "entities" : cradleBody,
                "propertyType" : PropertyType.APPEARANCE,
                "value" : color(0.16, 0.45, 0.85, 1.0)
            });
        }

        if (definition.showPayloadRefs)
        {
            // Reference 1: Samsung Galaxy A53 5G (screen + 32 MP punch-hole camera on +Y; rear camera bump on -Y)
            fCuboid(context, id + "refPhone", {
                "corner1" : vector(-pW / 2, clr, 0 * millimeter),
                "corner2" : vector(pW / 2, clr + pT, pH)
            });
            const phoneBody = qCreatedBy(id + "refPhone", EntityType.BODY);

            if (definition.phoneCornerRadius > 0.5 * millimeter)
            {
                const r = min(definition.phoneCornerRadius, pW / 2 - 1 * millimeter);
                const cornerEdges = qParallelEdges(qOwnedByBody(phoneBody, EntityType.EDGE), vector(0, 1, 0));
                try silent
                {
                    opFillet(context, id + "refPhoneFillet", {
                        "entities" : cornerEdges,
                        "radius" : r
                    });
                }
            }

            // Rear camera island protruding backward (-Y) into backplate relief cutout (+X, +Z)
            if (definition.cameraBumpThickness > 0.1 * millimeter)
            {
                fCuboid(context, id + "refRearCam", {
                    "corner1" : vector(pW / 2 - 27 * millimeter, clr - definition.cameraBumpThickness, pH - 42 * millimeter),
                    "corner2" : vector(pW / 2 - 5 * millimeter, clr, pH - 6 * millimeter)
                });
                opBoolean(context, id + "unionPhoneCam", {
                    "tools" : qUnion([phoneBody, qCreatedBy(id + "refRearCam", EntityType.BODY)]),
                    "operationType" : BooleanOperationType.UNION
                });
            }

            // Front 32 MP punch-hole camera marker on +Y face (top-centre)
            fCylinder(context, id + "refFrontCam", {
                "bottomCenter" : vector(0 * millimeter, clr + pT, pH - 7 * millimeter),
                "topCenter" : vector(0 * millimeter, clr + pT + 0.6 * millimeter, pH - 7 * millimeter),
                "radius" : 2.5 * millimeter
            });
            opBoolean(context, id + "unionFrontCam", {
                "tools" : qUnion([phoneBody, qCreatedBy(id + "refFrontCam", EntityType.BODY)]),
                "operationType" : BooleanOperationType.UNION
            });

            setProperty(context, {
                "entities" : phoneBody,
                "propertyType" : PropertyType.NAME,
                "value" : "REF: Galaxy A53 5G (Screen +Y)"
            });
            setProperty(context, {
                "entities" : phoneBody,
                "propertyType" : PropertyType.APPEARANCE,
                "value" : color(0.15, 0.18, 0.24, 0.65)
            });

            // Reference 2: Bottom right-angle USB-C plug + cable bend keep-out zone
            fCuboid(context, id + "refUsbc", {
                "corner1" : vector(-10 * millimeter, clr, -definition.usbcClearance),
                "corner2" : vector(10 * millimeter, clr + pT + 4 * millimeter, 0 * millimeter)
            });
            const usbcBody = qCreatedBy(id + "refUsbc", EntityType.BODY);
            setProperty(context, {
                "entities" : usbcBody,
                "propertyType" : PropertyType.NAME,
                "value" : "REF: USB-C Plug & Bend Keep-Out"
            });
            setProperty(context, {
                "entities" : usbcBody,
                "propertyType" : PropertyType.APPEARANCE,
                "value" : color(0.95, 0.42, 0.10, 0.55)
            });

            // Reference 3: ESP32-C3 SuperMini (22.5 x 18 x 6 mm) inside torso cavity
            fCuboid(context, id + "refEsp32", {
                "corner1" : vector(-9 * millimeter, -(wall + standoff + 8 * millimeter), 10 * millimeter),
                "corner2" : vector(9 * millimeter, -(wall + standoff + 2 * millimeter), 32.5 * millimeter)
            });
            const espBody = qCreatedBy(id + "refEsp32", EntityType.BODY);
            setProperty(context, {
                "entities" : espBody,
                "propertyType" : PropertyType.NAME,
                "value" : "REF: ESP32-C3 SuperMini (Internal)"
            });
            setProperty(context, {
                "entities" : espBody,
                "propertyType" : PropertyType.APPEARANCE,
                "value" : color(0.12, 0.72, 0.38, 0.85)
            });
        }

        if (definition.showChestRef)
        {
            const cW = definition.chestWidthEst;
            const cH = definition.collarToWaistEst;
            const torsoBackY = -(wall + standoff + 65 * millimeter);
            const torsoFrontY = -(wall + standoff);
            fCuboid(context, id + "refChest", {
                "corner1" : vector(-cW / 2, torsoBackY, 0 * millimeter),
                "corner2" : vector(cW / 2, torsoFrontY, cH)
            });
            const chestBody = qCreatedBy(id + "refChest", EntityType.BODY);
            setProperty(context, {
                "entities" : chestBody,
                "propertyType" : PropertyType.NAME,
                "value" : "REF: Provisional Torso Envelope [PHOTO_EST]"
            });
            setProperty(context, {
                "entities" : chestBody,
                "propertyType" : PropertyType.APPEARANCE,
                "value" : color(0.95, 0.78, 0.15, 0.25)
            });
        }
    },
    {
        phoneHeight : 159.6 * millimeter,
        phoneWidth : 74.8 * millimeter,
        phoneThickness : 8.1 * millimeter,
        phoneCornerRadius : 8.5 * millimeter,
        cameraBumpThickness : 2.2 * millimeter,
        usbcClearance : 16.0 * millimeter,
        clearanceXY : 0.4 * millimeter,
        wallThickness : 2.8 * millimeter,
        frontLipWidth : 2.2 * millimeter,
        mountStandoff : 10.0 * millimeter,
        buildCradle : true,
        showPayloadRefs : true,
        showChestRef : true,
        chestWidthEst : 140.0 * millimeter,
        collarToWaistEst : 150.0 * millimeter
    });
