# Life Journey

A game about walking through a life one memory at a time and choosing what to carry. Moving from Godot 4 to Unity 6.3. This repo is **public**.

## Read first

`docs/BOARD.md` for what's happening, then the document for your job: `docs/PRODUCT.md`, `docs/GAME_SPEC.md`, `docs/ARCHITECTURE.md`, `docs/ART_BIBLE.md`, `docs/PLAN.md`, `docs/DECISIONS.md`. The shared interface is `docs/contracts/CONTENT.md`.

`docs/` replaces the January files (`GAME_DESIGN.md`, `ART_DIRECTION.md`, `PROJECT_PROMPT.md`, `README.md`, `TASKBOARD.md`, `DEPLOY.md`) where they disagree. Those and the Godot project stay as reference until the Unity slice is accepted.

## Working agreement

- Treat requests as goals. Choose the steps; ask only about direction, irreversible actions or real ambiguity.
- The owner session picks jobs from the backlog in `docs/BOARD.md` and briefs the roles in `.claude/agents/`. Adding to the backlog, passing a gate, merging and releasing belong to the creator.
- Each role edits only its own files. The owner edits the contract.
- Verify changes with the `verify` skill and show the evidence. Reported, verified and accepted are three separate states.
- Never say something works in Unity unless the Editor ran it.
- Fix causes. Don't skip or loosen a test to make it pass.
- Read `docs/SECURITY.md` before touching saves, analytics or anything public.
- Pull requests include Testing, Risk and How to revert.

## Where work runs

Cloud: rules, tests, content, Blender models, docs and review. Mac with Unity: opening the project, scenes, lighting, builds and feel.
