# Repository Workflow Notes

- Read `/workspace/PLP/SKILL.md` before making changes anywhere in this repository.
- Follow the code change tagging/comment rules defined in `SKILL.md` for edits in this repo.
- Before editing files under `StitchingImage/Stitch_Tools/RobotManager/`, read `ImageGrid_Refactor.md` and `StitchingImage/Stitch_Tools/RobotManager/RobotOrderer.md` as required design references.
- During this refactor, preserve the public `OrderGraph` shape and existing enums unless a task explicitly requests changing them.
- Do not remove the legacy graph path until parallel validation confirms the replacement behavior.
- For visual changes affecting `PathCanvasControl` or `OffsetPreviewControl`, perform a manual check and capture a screenshot when tooling allows.
