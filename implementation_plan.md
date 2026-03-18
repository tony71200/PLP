# Implementation Plan

## Goal Description
1. Restructure the `tableLayoutPanel1` in [MainForm.Designer.cs](file:///h:/005_Project/2601_StitchingProj/PLP/StitchingImage/MainForm.Designer.cs) so that the layout is defined at design-time rather than manipulated at runtime via [ConfigureFilenamePatternLayout](file:///h:/005_Project/2601_StitchingProj/PLP/StitchingImage/MainForm.cs#319-380).
2. Combine `_cmbCorner` and `_cmbRobotDir` into a single combo box `_cmbScanDirection` to prevent invalid selections (e.g. TopLeft to Left).
3. Review [RobotOrderer](file:///h:/005_Project/2601_StitchingProj/PLP/StitchingImage/Stitch_Tools/RobotManager/RobotOrderer.cs#12-836) and write an analysis document [RobotOrderer.md](file:///C:/Users/tony_0712/.gemini/antigravity/brain/49a30b8d-229a-4eb0-8783-93610c4731dc/RobotOrderer.md) regarding row/column orientation and missing data fallbacks.

## Proposed Changes

### UI & Layout
#### [MODIFY] [MainForm.Designer.cs](file:///h:/005_Project/2601_StitchingProj/PLP/StitchingImage/MainForm.Designer.cs)
- Redefine `tableLayoutPanel1` to physically contain `_txtFilenamePattern`, `_btnChangeFormat`, and `_btnReloadByPattern` in its first row, instead of doing this dynamically.
- Adjust rows/columns to fit the old dynamic layout: Row 0 (Filename pattern), Row 1 (Folder browse), Row 2 (Output folder), Row 3 (Gap/Row factors), Row 4 (Alpha/Beta & FlyNode).
- Remove `_cmbCorner`, `_cmbRobotDir`, and their respective labels (`label4`, `label5`) from `tableLayoutPanel2`.
- Add a new ComboBox `_cmbScanDirection` (with items like "TopLeft -> Right", "TopLeft -> Down", etc.) and label `_lblScanDirection`.

#### [MODIFY] [MainForm.cs](file:///h:/005_Project/2601_StitchingProj/PLP/StitchingImage/MainForm.cs)
- Delete [ConfigureFilenamePatternLayout()](file:///h:/005_Project/2601_StitchingProj/PLP/StitchingImage/MainForm.cs#319-380).
- Inside [MainForm_Load](file:///h:/005_Project/2601_StitchingProj/PLP/StitchingImage/MainForm.cs#610-617) or constructor, set initial value for `_cmbScanDirection`.
- Replace `CurrentCorner` and `CurrentRobotDir` properties. Map `_cmbScanDirection.SelectedIndex` to the 8 valid combined values of `StartCorner` and `RobotMovement`.
- Update [ApplySystemConfigToUi()](file:///h:/005_Project/2601_StitchingProj/PLP/StitchingImage/MainForm.cs#755-775) to interpret `SystemConfig.StartCorner` and `RobotMovement` and map it back to `_cmbScanDirection.SelectedIndex`.

### Algorithm Review
#### [NEW] [RobotOrderer.md](file:///C:/Users/tony_0712/.gemini/antigravity/brain/49a30b8d-229a-4eb0-8783-93610c4731dc/RobotOrderer.md)
- Analyze the [RobotOrderer.cs](file:///h:/005_Project/2601_StitchingProj/PLP/StitchingImage/Stitch_Tools/RobotManager/RobotOrderer.cs) code, explicitly detailing scenarios:
  - Both Position and Coordinates exist.
  - Position is missing.
  - Coordinates are missing.
  - Both are missing (FlyNode fallback).
- Discuss the inconsistency between directional layout (Rows vs Columns) and the graph searching algorithms ([OrderMode](file:///h:/005_Project/2601_StitchingProj/PLP/StitchingImage/MainForm.cs#188-202)).

## Verification Plan

### Manual Verification
1. Open the project in Visual Studio.
2. View [MainForm](file:///h:/005_Project/2601_StitchingProj/PLP/StitchingImage/MainForm.cs#23-1503) in the Designer to verify the table layout renders correctly without code-behind manipulation.
3. Build and run the application.
4. Verify the `Scan Direction` combo box properly selects both Corner and Direction.
5. Provide a test image folder (or sample dataset) to see if modifying the Scan Direction updates the grid correctly.
