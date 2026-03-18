# RobotOrderer Algorithm Review

## Overview
[RobotOrderer.cs](file:///h:/005_Project/2601_StitchingProj/PLP/StitchingImage/Stitch_Tools/RobotManager/RobotOrderer.cs) is responsible for receiving an unordered list of [ImageInfo](file:///h:/005_Project/2601_StitchingProj/PLP/StitchingImage/Stitch_Tools/RobotManager/Domain.cs#11-20) tiles and organizing them into an [OrderGraph](file:///h:/005_Project/2601_StitchingProj/PLP/StitchingImage/Stitch_Tools/RobotManager/Domain.cs#97-104). This graph tells the stitcher which images border each other and the sequence they should be patched together.

## 1. Missing Data Fallbacks
The system's behavior changes drastically depending on the availability of [PositionId](file:///h:/005_Project/2601_StitchingProj/PLP/StitchingImage/Stitch_Tools/RobotManager/RobotOrderer.cs#472-482) and `XRobot`/`YRobot` coordinates:

| Case | Condition | Fallback Strategy | Issues |
|---|---|---|---|
| **Optimal** | Has both [Position](file:///h:/005_Project/2601_StitchingProj/PLP/StitchingImage/Stitch_Tools/RobotManager/RobotOrderer.cs#384-390) and [Coordinates](file:///h:/005_Project/2601_StitchingProj/PLP/StitchingImage/Stitch_Tools/RobotManager/RobotOrderer.cs#370-383) | Estimates step sizes `dX`, `dY`. Forms spatial [ConnectedComponents](file:///h:/005_Project/2601_StitchingProj/PLP/StitchingImage/Stitch_Tools/RobotManager/RobotOrderer.cs#325-369). Forms rows by [ClusterRowsBySecondaryAxis](file:///h:/005_Project/2601_StitchingProj/PLP/StitchingImage/Stitch_Tools/RobotManager/RobotOrderer.cs#532-575). | High accuracy, spatial validation prevents bad clusters. |
| **Missing Position** | Missing [PositionId](file:///h:/005_Project/2601_StitchingProj/PLP/StitchingImage/Stitch_Tools/RobotManager/RobotOrderer.cs#472-482) only | Defaults to `shouldUseFlyNode = true`. | Discards perfectly good `X/Y` coordinates and relies strictly on blind index-based slicing. **Recommendation: Fallback to Coordinates clustering instead of FlyNode!** |
| **Missing Coordinates** | Missing `X/Y` | Defaults to `shouldUseFlyNode = true`. | Missing coordinates means `dX/dY` become `NaN`. FlyNode groups them by ID. |
| **Both Missing** | No Pos + No Coords | Uses [FlyNodeTraditional](file:///h:/005_Project/2601_StitchingProj/PLP/StitchingImage/Stitch_Tools/RobotManager/RobotOrderer.cs#432-471) based on `opt.FlyNodeInterval` (e.g. 11). | Blindly assumes fixed grid lengths. Fails on dropped frames. |

## 2. Row vs Column Ambiguity
When users select `RobotMovement = Up` or `Down`, the system clusters by the `X` axis (creating Vertical Columns). However, the internal structures still call this [OrderedRow](file:///h:/005_Project/2601_StitchingProj/PLP/StitchingImage/Stitch_Tools/RobotManager/Domain.cs#105-112). 
- Horizontal movement: [OrderedRow](file:///h:/005_Project/2601_StitchingProj/PLP/StitchingImage/Stitch_Tools/RobotManager/Domain.cs#105-112) = Array of images across X.
- Vertical movement: [OrderedRow](file:///h:/005_Project/2601_StitchingProj/PLP/StitchingImage/Stitch_Tools/RobotManager/Domain.cs#105-112) = Array of images down Y.

## 3. OrderMode Inconsistencies
The [OrderMode](file:///h:/005_Project/2601_StitchingProj/PLP/StitchingImage/MainForm.cs#188-202) decides how the graph traverses between rows:
- [Snake](file:///h:/005_Project/2601_StitchingProj/PLP/StitchingImage/Stitch_Tools/RobotManager/RobotOrderer.cs#576-595): Simple zigzag.
- [Branch](file:///h:/005_Project/2601_StitchingProj/PLP/StitchingImage/Stitch_Tools/RobotManager/Domain.cs#127-133): Stitches Row 2 from the Head/Tail of Row 1.
- `BranchDown`: A parallel stitch where Every element of Row N bridges to Row N+1.

**The Bug**: If `RobotMovement` is vertical, the rows are columns. `BranchDown` will thus link elements of Column 0 to Column 1 (i.e., branching *right/left* instead of *down*). The naming "BranchDown" in the UI is highly confusing when the primary movement is vertical, causing user inconsistency.

## Summary of Fixes Needed in RobotOrderer
1. Stop triggering [FlyNode](file:///h:/005_Project/2601_StitchingProj/PLP/StitchingImage/Stitch_Tools/RobotManager/RobotOrderer.cs#605-682) when only [Position](file:///h:/005_Project/2601_StitchingProj/PLP/StitchingImage/Stitch_Tools/RobotManager/RobotOrderer.cs#384-390) is missing; use coordinates instead!
2. Clarify to users that branching behaves differently when mapping Vertically vs Horizontally.
