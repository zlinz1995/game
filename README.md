# Production Behavioral Health Room Source Patch

This patch is additive. It does not modify gameplay scripts.

## Apply

1. Copy `SourcePatch/Assets/ProductionRoomUpgrade` into the Unity project's `Assets` folder.
2. Open the scene that contains the current behavioral health room.
3. In Unity, run `Tools > Production Room > Upgrade Active Behavioral Health Room`.
4. Save the scene.

## What It Adds

- Generated physically based materials with albedo, normal, roughness, ambient occlusion, and metallic/smoothness support.
- Painted drywall, acoustic ceiling tile, speckled hospital vinyl flooring, laminate wood, brushed aluminum, powder-coated steel, rubber rail, fabric, glass, and molded hospital plastic materials.
- Hospital room architectural details: coved baseboards, door/window trim, recessed window, ceiling grid, wall protection rails, outlets, medical headwall, nurse call, light switch, HVAC grille, smoke detector, privacy curtain track, fluorescent ceiling panels, and reflection probe.
- Realistic compact inpatient furniture and props: bed, wardrobe, nightstand, overbed table, patient chair, TV, whiteboard, trash can, blinds, books, tissue box, cup, water pitcher, remote, paperwork, worksheets, marker, and clock.
- Best-effort lighting and presentation upgrades: soft clinical light panels, indirect fill, HDR camera settings, reflection probe, ambient lighting, and optional Post Processing Stack v2 AO, subtle bloom, natural exposure, and ACES tonemapping.

## Notes

- The patch preserves room layout by building production visual detail around a compact real-world hospital room footprint centered at the scene origin.
- Existing scene renderers with names like `wall`, `floor`, `door`, `bed`, `chair`, `rail`, or `frame` receive generated PBR materials automatically.
- Existing MonoBehaviours and script files are not edited.
- If the scene uses a different origin, move the generated root object named `Production Psychiatric Inpatient Room Upgrade` after running the tool.
