# AGENTS.md

## Project Overview
- **Project:** `PLP` / `StitchingImage`
- **Stack:** C#, Windows Forms, .NET Framework 4.8
- **Solution:** `PLP.sln`
- **Main executable project:** `StitchingImage/StitchingImage.csproj`
- **Primary responsibility of this folder:** build image ordering graphs/components for robot-captured tiles before matching and stitching
- **Why this file exists:** keep the ordering algorithm note next to `RobotOrderer.cs` so maintainers can read code and algorithm rules side-by-side

## Scope
- This note is for files under `StitchingImage/Stitch_Tools/RobotManager/`
- Read this file before changing:
  - `RobotOrderer.cs`
  - `Domain.cs`
  - `OrderStitchRunner.cs`
  - `StitchingImage.cs`

## Key Files
- `Domain.cs` — domain models such as `ImageInfo`, `OrderOptions`, `OrderGraph`, `OrderedRow`, and enums used by the orderer
- `RobotOrderer.cs` — builds components, rows, and stitch graphs from image metadata
- `OrderStitchRunner.cs` — consumes the generated graph/order for matching and stitching execution
- `StitchingImage.cs` — final image composition and save pipeline

## Environment Notes
- Target framework is **.NET Framework 4.8**
- The project currently references local/packaged dependencies such as **HALCON** and **OpenCvSharp**
- Some build/run flows require Windows and local native dependencies; do not assume they are available in every environment

## Commands
- `msbuild PLP.sln /t:Build /p:Configuration=Debug` — build the solution in Debug mode
- `msbuild PLP.sln /t:Build /p:Configuration=Release` — build the solution in Release mode
- `nuget restore PLP.sln` — restore NuGet packages when package references are missing
- `git diff -- StitchingImage/Stitch_Tools/RobotManager/RobotOrderer.cs` — review algorithm changes
- `git diff -- StitchingImage/Stitch_Tools/RobotManager/RobotOrderer.md` — review documentation changes in this file

## Code Style For This Area
- Keep business meaning explicit: prefer `Position`, `Coordinates`, `ManualRow`, `ManualColumn` terminology over vague fallback names
- When changing ordering logic, keep row construction and graph construction clearly separated in code and in comments
- Avoid introducing hidden metadata fallbacks; if a mode depends on coordinates or `PositionId`, state that directly in code/comments
- Preserve the existing enum vocabulary: `StartCorner`, `RobotMovement`, `ClusterOrderMode`, `OrderMode`
- Prefer small helper methods when separating business cases instead of packing more conditions into `BuildOrdersForGroup()`

## Algorithm Overview

### `BuildOrdersForGroup()` flow
1. Validate input
   - `images == null` throws
   - empty input returns an empty `OrderedGroupResult`
2. Detect usable metadata
   - `hasCoordinateMetadata`: every image has valid `XRobot` and `YRobot`
   - `hasPositionMetadata`: every image has `PositionId`
   - `useManualFallback = !hasCoordinateMetadata && !hasPositionMetadata`
3. Choose the effective clustering source
   - if all images have `PositionId` -> force `ClusterOrderMode.Position`
   - else if all images have coordinates -> force `ClusterOrderMode.Coordinates`
   - else keep `opt.ClusterOrder` and enter manual fallback flow
4. Build components
   - manual fallback: one component, sorted by `ImageId`
   - position mode: `BuildComponentsByPosition()`
   - coordinate mode: `EstimateTypicalStep()` + `ConnectedComponents()` + `CompareComponents()`
5. Build rows/lanes inside each component
   - `BuildRowsByPosition()` for position mode
   - `BuildRowsByCoordinates()` for coordinate mode
   - `BuildManualRows()` or `BuildManualColumns()` for manual fallback
6. Build graph
   - `BuildGraph()` for metadata-driven modes
   - `BuildGraphManual()` for manual fallback
7. Compute `SpecialGapEdges`

## Data Cases

### Case 1 — Has `PositionId` and has `XRobot/YRobot`
- Effective behavior: prefer **position ordering**
- Expected path:
  - `effectiveClusterOrder = Position`
  - `BuildComponentsByPosition()`
  - `BuildRowsByPosition()`
  - `BuildGraph()`
- Note:
  - coordinates may still affect downstream behavior such as bounds, special-gap detection, and row reversal in `BuildStitchRows()` / `BuildStitchColumns()`

### Case 2 — Missing `PositionId`, but still has coordinates
- Effective behavior: use **coordinate ordering**
- Expected path:
  - `effectiveClusterOrder = Coordinates`
  - `ConnectedComponents()`
  - `BuildRowsByCoordinates()`
  - `BuildGraph()`
- Use this when coordinates reflect the real physical tile layout

### Case 3 — Has `PositionId`, but missing coordinates
- Effective behavior: still prefer **position ordering**
- Expected path:
  - `effectiveClusterOrder = Position`
  - `BuildComponentsByPosition()`
  - `BuildRowsByPosition()`
  - `BuildGraph()`
- Caution:
  - this mode still has some downstream coordinate coupling
  - `EstimateTypicalStep()`, `BuildSpecialGapEdges()`, and graph-side row normalization can become unstable when coordinates are absent or `NaN`

### Case 4 — Missing both `PositionId` and coordinates
- Effective behavior: **manual fallback**
- Expected path:
  - `useManualFallback = true`
  - one component sorted by `ImageId`
  - `BuildManualRows()` or `BuildManualColumns()` based on `opt.ClusterOrder`
  - `BuildGraphManual()`
- Use this only when real metadata cannot be trusted or does not exist

## When To Use Each Ordering Mode

### Coordinate ordering
Use when:
- all images have valid coordinates
- `PositionId` is incomplete or unavailable
- layout should follow physical robot positions

Core functions:
- `EstimateTypicalStep()`
- `ConnectedComponents()`
- `ClusterRowsBySecondaryAxis()`
- `ApplySnakeDirection()` -> ApplyZigzagDirection()
- `BuildGraph()`

### Position ordering
Use when:
- all images have `PositionId`
- `PositionId` encodes scan order more reliably than physical coordinates

Core functions:
- `BuildPositionRows()`
- `BuildComponentsByPosition()`
- `BuildRowsByPosition()`
- `BuildGraph()`

### `Manual Row`
Use when:
- neither coordinates nor `PositionId` are available for the full group
- `FlyNodeInterval` should be interpreted as images-per-row
- the maintainer/user wants horizontal logical lanes based on `ImageId`

Core functions:
- `BuildManualRows()`
- `BuildManualLanes(..., horizontalLayout: true)`
- `BuildGraphManual()`

### `Manual Column`
Use when:
- neither coordinates nor `PositionId` are available for the full group
- `FlyNodeInterval` should be interpreted as images-per-column
- the maintainer/user wants vertical logical lanes based on `ImageId`

Core functions:
- `BuildManualColumns()`
- `BuildManualLanes(..., horizontalLayout: false)`
- `BuildGraphManual()`

## Option Relationships

### `ClusterOrderMode`
Controls which metadata source is used to understand the layout before graph building.
- `Coordinates` — derive rows/components from `XRobot/YRobot`
- `Position` — derive rows/components from `PositionId`
- `ManualRow` — derive rows from `ImageId` chunks
- `ManualColumn` — derive columns from `ImageId` chunks

Important:
- `BuildOrdersForGroup()` overrides this mode when full real metadata is available
- manual modes are only honored when both metadata sources are missing

### `StartCorner`
Controls which corner is treated as the layout origin.

It affects:
- component ordering in `CompareComponents()`
- row grouping/sorting in `ClusterRowsBySecondaryAxis()`
- lane ordering in `BuildManualLanes()`
- row normalization in `BuildStitchRows()` / `BuildStitchColumns()`

### `RobotMovement`
Controls the primary travel axis and the forward direction of the first lane.

It affects:
- whether the move is horizontal (`Left/Right`) or vertical (`Up/Down`)
- step estimation thresholds and row tolerance
- row sorting in coordinate mode
- zigzag direction in `ApplySnakeDirection()` -> ApplyZigzagDirection()
- manual lane direction in `BuildManualLanes()`
- how manual graph links are written to `HNext` / `VNext`

### `OrderMode`
Controls how already-built rows/columns are connected in the stitch graph.
- `Zigzag` — tail of current row/column connects to tail of next row/column and next row/column is reversed
- `Branch` — head of current row connects to head of next row
- `BranchDown` — corresponding nodes connect row-to-row by index

Important:
- `OrderMode` does **not** decide how rows are discovered
- `OrderMode` decides graph traversal topology after rows already exist

## Current Inconsistencies To Watch

### Layout order vs flatten order
There are two different layers in the current implementation:
1. row/lane construction (`BuildRowsByCoordinates()`, `BuildRowsByPosition()`, `BuildManualRows()`, `BuildManualColumns()`)
2. final stitch traversal (`BuildGraph()`, `BuildGraphManual()`, `OrderFlattener.Flatten()`)

This means a row that looks correct at the layout level may still be reversed or traversed differently in the final graph.

### Metadata mode can re-normalize rows
In metadata-driven modes:
- `BuildGraph()` may call `BuildStitchRows()` or `BuildStitchColumns()`
- for non-`Zigzag` modes, these helpers may reverse `OrderedRow.Sequence` to align heads with the selected spine/corner

Consequence:
- `OrderedRow.Sequence` produced earlier is not always the final traversal order used by `Flatten()`

### Manual mode does not normalize the same way
In manual fallback:
- `BuildGraphManual()` does not call `BuildStitchRows()` / `BuildStitchColumns()`
- manual rows/columns are therefore consumed more directly

Consequence:
- `Branch` and `BranchDown` can behave differently between metadata mode and manual mode, even if the user expects similar semantics

### Position mode still has coordinate coupling
Even when `Position` wins the mode selection, non-`Zigzag` graph normalization may still depend on `XRobot/YRobot`.

Consequence:
- position-only datasets can still behave unpredictably when coordinates are missing or invalid

### Manual graph link semantics differ
In manual mode:
- `Left/Right` movement writes in-lane links to `HNext`
- `Up/Down` movement writes in-lane links to `VNext`

In metadata mode:
- `BuildGraph()` conceptually treats in-row edges as `HNext` and row-to-row edges as `VNext`
- `OrderFlattener.Flatten()` walks `graph.Rows`, not `LinksById`

Consequence:
- any caller that reads `LinksById` directly must be reviewed carefully when comparing manual and metadata flows

## Verification Examples

### `OrderMode = Zigzag`
Expected for a `TopLeft` / `Right` 2x3 layout:
- row 0: `A -> B -> C`
- row 1: `F -> E -> D`
- transition: `C -> D`
- flattened expectation: `A->B, B->C, C->D, D->E, E->F`

### `OrderMode = Branch`
Expected for a `TopLeft` / `Right` 2x3 layout with left spine:
- row 0: `A -> B -> C`
- row 1 should normalize to `D -> E -> F`
- vertical branch: `A -> D`
- flattened expectation: `A->B, B->C, A->D, D->E, E->F`

### `OrderMode = BranchDown`
Expected for a `TopLeft` / `Right` 2x3 layout:
- row 0: `A -> B -> C`
- row 1: `D -> E -> F`
- vertical edges: `A->D, B->E, C->F`
- current implementation note: horizontal edges are only emitted for the first row in `BranchDown`

### `ClusterOrderMode = Coordinates`
Example data:
- top row: `A(0,10) B(10,10) C(20,10)`
- bottom row: `D(0,0) E(10,0) F(20,0)`
- options: `StartCorner = TopLeft`, `RobotMovement = Right`

Expected:
- row clustering yields `[A,B,C]` and `[D,E,F]`
- zigzag mode then yields `[A,B,C]` and `[F,E,D]`

### `ClusterOrderMode = Position`
Example ordered by `ImageId` with `PositionId` values:
- `A:0, B:1, C:2, D:2, E:1, F:0`

Expected:
- one increasing run `0,1,2`
- then a new row when the direction flips to `2,1,0`
- resulting rows: `[A,B,C]` and `[D,E,F]`

### `Manual Row`
Example:
- no coordinates
- no `PositionId`
- `ImageId = 1,2,3,4,5,6`
- `FlyNodeInterval = 3`

Expected:
- chunks: `[1,2,3]`, `[4,5,6]`
- lane direction depends on `StartCorner` and `RobotMovement`
- common zigzag-like result for `TopLeft` / `Right`: `[1,2,3]`, `[6,5,4]`

### `Manual Column`
Example:
- no coordinates
- no `PositionId`
- `ImageId = 1,2,3,4,5,6`
- `FlyNodeInterval = 2`

Expected:
- chunks interpreted as logical columns: `[1,2]`, `[3,4]`, `[5,6]`
- first column and in-column direction depend on `StartCorner`, `RobotMovement`, and lane parity

## Testing Guidance
- For logic changes, validate all three layers when possible:
  - `component.Graph.Rows`
  - `component.Graph.LinksById`
  - `OrderFlattener.Flatten(component.Graph)`
- Do not validate by row layout alone; flatten order is the real stitch traversal
- When updating fallback logic, test at least the four metadata-availability cases listed above
- When updating `Branch` or `BranchDown`, compare metadata-driven and manual flows explicitly

## Always Do
- Keep this file aligned with the behavior of `RobotOrderer.cs`
- Update examples when changing row reversal or graph traversal semantics
- Re-check both row-level order and flattened graph order after algorithm edits
- Prefer documenting any forced mode override in `BuildOrdersForGroup()`

## Ask First
- Before changing enum meaning exposed to UI/business settings
- Before changing `FlyNodeInterval` semantics for manual modes
- Before removing coordinate coupling from position mode if downstream consumers still depend on current behavior
- Before changing `BranchDown` traversal semantics without confirming expected stitch output

## Never Do
- Do not assume `opt.ClusterOrder` will be honored when full coordinates or full `PositionId` metadata exists
- Do not treat `OrderedRow.Sequence` as the final stitch order without checking graph normalization and flattening
- Do not mix manual fallback rules into position/coordinate modes unless the code explicitly requires it
- Do not update `RobotOrderer.cs` without checking the impact on `OrderFlattener.Flatten()` consumers
