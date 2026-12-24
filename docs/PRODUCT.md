# Life Journey: product brief

Owner of this file: Game Director. Detail lives in `GAME_SPEC.md`; data rules live in `contracts/CONTENT.md`.

## In one sentence

You walk through a life one memory at a time, and at the end of each chapter you pack a box that holds three things.

## Who it is for

- Adults who have moved out of somewhere that mattered, and who will give a quiet game ten minutes in a browser.
- People who rarely play games. If it needs more than walking and one button, it has lost them.
- Not for people who want challenge, optimisation or a branching plot.

## The feeling

You cannot take everything with you. What you take changes the next place you live. What you leave does not vanish; it stays where it was, without you.

The first version described this feeling in captions. This version has to make the player do it: handle nine things, pick at most three, then live in the room that results.

## Principles, in priority order

When two conflict, the higher one wins.

1. **Anyone can finish.** No fail states, no blocked paths, every control on screen. The last build broke this, so it comes first.
2. **Do first, read second.** The player's hands cause something, then one line of text appears. Text never stands in for an event.
3. **Every choice is visible later.** If the game asks for a decision, an object, a sound or a light must differ because of it.
4. **No choice is graded.** Keeping three, one or none are all complete endings. Absence can be sad, funny or a relief.
5. **Specific beats universal.** A tin bus with three wheels, not "my first treasures".
6. **Honest about other lives.** We show the player's own runs or results we computed. We never invent what other players did.
7. **Small enough to finish.** Reuse a verb, a prop or a room before making a new one.

## Non-goals

- Combat, including symbolic "battles"
- Visible stats, scores, completion percentages or achievements
- Dialogue trees, voice acting, a named protagonist
- Free camera, jumping, open areas, inventory screens
- Online accounts, player analytics, leaderboards
- Mobile and touch in the slice (web on a computer first, Mac second)
- College or any later chapter before the Home slice passes its playtest
- A claimed running time for the whole life, until a finished chapter has been timed

## How we would know it works

Test with five people who have not been told what the game is about. Five shows direction, not proof.

| Question | Working | Not working |
|---|---|---|
| Can they finish? | 5 of 5, no help | Anyone gets stuck |
| Did the choice register? | 4 of 5 name something in the last room that was there, or missing, because of what they packed | They describe the last room as "just the ending" |
| Did it cost anything? | 3 of 5 hesitate, swap an item or mention one they left | They pack the nearest three |
| Is it more than captions? | 3 of 5 mention something they did before any line they read | They call it a story you click through |
| Do they want another life? | 2 of 5 choose "Pack again" unprompted | Nobody does |

If the choice does not register, fix the last room before building anything else. If it registers but costs nothing, the nine objects are not specific enough and need rewriting. If both fail after one revision, the central mechanic is wrong and the project should stop and rethink, not add chapters.

## Privacy

The repository is public. Every family detail in the game is invented. Nothing in it should be read as the creator's life, and no real person's details go into content, commits or documents.
