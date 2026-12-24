# Board

**Checkpoint 2026-12-24.** Gate G0 accepted by the creator. Phase P1, starting with job 6 on the Mac. Reported, verified and accepted are separate states; only the creator accepts.

| # | Job | Role | Authority | State |
|---|---|---|---|---|
| 1 | Review the Godot version | Owner | Read only | Accepted at G0 |
| 2 | Product and game spec, Home content | Game director | Write own files | Accepted at G0. Unity not opened |
| 3 | C# rules, tests, Unity project files | Gameplay engineer | Write own files | Accepted at G0. Unity not opened |
| 4 | Five dioramas, props, protagonist, art bible | Art director | Write own files | Accepted at G0. Unity not opened |
| 5 | Independent check of 2-4 | QA lead | Read only | Done. Fixes re-checked, no blocker found; last three edits checked by the owner only |

## Backlog, in order

| # | Job | Role | Runs | Needs |
|---|---|---|---|---|
| 6 | First open in Unity, greybox playable | Unity integrator | Mac | Ready |
| 13 | Repeatable screenshot check of all five sets in Unity | Unity integrator, gameplay engineer | Mac | 6 |
| 7 | Dioramas in the scene, lighting pass | Unity integrator, art director | Mac | 6 |
| 8 | Keep/release consequence | Gameplay engineer | Cloud, then Mac | 6 |
| 9 | Three key interactions | Game director, gameplay engineer | Both | 8 |
| 10 | Audio sketch | Audio designer | Cloud | G1 |
| 11 | Web build and budget check | Unity integrator | Mac | 7 |
| 12 | Playtest with five people | Creator | In person | 8, 9, 11 |

## Top risks

1. **Nobody has opened this in Unity yet.** Job 6 comes first for that reason.
2. **It may look good and still be dull.** G2 tests the mechanic before we polish.
3. **Scripted art can look generic.** The creator judges the renders at G0.
