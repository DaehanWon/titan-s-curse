# Titan's Curse — Implementation Guide

This file is the working context for implementing the game described in `requirements.pdf`.
Read it fully at the start of every session before doing anything else.

## What this project is

A single-player keyboard boss-fight game written in **F# on .NET 10**, using the
**Raylib-cs** NuGet package for windowed graphics. The player parries a giant Titan's
telegraphed attacks across three lanes. The full behavioural contract is the requirements
document `requirements.pdf` at the repo root — that document is the source of truth, and
the final code must satisfy every requirement R1.1 through R9.3 exactly as written.

If anything here ever disagrees with `requirements.pdf`, the PDF wins. Do not invent
features, do not drop features, do not "improve" the design. Implement the spec.

## Authorship and tone — read this carefully

This code is submitted as the author's own work for a university course. It must read like
a competent student wrote it by hand, not like it was generated. This is a hard constraint,
not a stylistic preference. Concretely:

- **Comments**: only where a human would actually leave one — a non-obvious timing constant,
  a reason for an unusual choice, a short note above a tricky block. No comment should restate
  what the code plainly says. Never write banner comments, decorative separators, or
  "// ---- section ----" dividers. Never comment every function. A typical 80-line file
  might have two or three comments, sometimes zero. If a function name and its body are
  self-explanatory, leave it alone.
- **No emoji anywhere.** Not in code, comments, commit messages, or the README.
- **No marketing language.** The README is plain and practical: how to build, how to run,
  what the keys do. No "blazingly fast", no "robust", no "seamless", no feature-list bullets
  with adjectives.
- **Commit messages**: short, lowercase-ish, factual. "add parry window logic",
  "fix phase 2 transition timing", "wire up counter zoom". Not "feat: implement
  comprehensive parry system with full state management". One line is usually enough.
- **Variability is human.** Real code is not uniformly formatted to perfection in every
  corner. Don't force every file into an identical template. Let helper functions sit where
  they're used. This does not mean write sloppy code — it means don't write code that looks
  machine-stamped.
- **F# style**: idiomatic but not show-offy. Prefer discriminated unions and records for
  state, pattern matching over if-chains where it reads better, `match` for the attack/phase
  logic. Don't reach for advanced features (computation expressions, active patterns,
  type providers) unless they genuinely simplify something. A student knows the basics well
  and uses them cleanly.

If you ever catch yourself writing a comment that explains the obvious, or a commit message
that sounds like a changelog entry from a framework, stop and rewrite it.

## Tech and environment facts (verified)

- Target framework: `net10.0`. The `.fsproj` sets `<TargetFramework>net10.0</TargetFramework>`.
- Dependency: exactly one NuGet package, `Raylib-cs` version `7.0.2` (the 7.x line).
  Reference it as `<PackageReference Include="Raylib-cs" Version="7.0.2" />`.
  Raylib-cs bundles native binaries for win-x64, osx-x64, osx-arm64, linux-x64 under its
  `runtimes/` folder, so a plain `dotnet run` restores and copies the right native library
  with no extra setup on Windows and macOS. On Linux the usual desktop GL/X11 libs must be
  present; the README notes this.
- .NET 10 loads the net8.0-targeted Raylib-cs.dll fine (standard cross-version compat).
- Raylib-cs 7.x API: the static class is `Raylib`, enums like `KeyboardKey`, colors via the
  `Color` struct or `Color.RED` style constants, `Raylib.GetFrameTime()` returns seconds as a
  float. Verify exact names against the installed package once it's restored — do not guess
  signatures. If a call doesn't compile, read the actual package surface (the generated XML
  or go-to-definition) rather than trying variants blindly.

## Repository layout (target)

```
titans-curse/
  README.md
  requirements.pdf
  .gitignore
  src/
    TitansCurse/
      TitansCurse.fsproj
      Config.fs      # all numeric constants from the spec, one place
      State.fs       # game state types (DUs/records), no logic
      Attacks.fs     # attack pattern definitions A1..A6 and lane data
      Phases.fs      # phase selection, attack scheduling, RNG
      Effects.fs     # camera shake, white flash, hitstop, zoom timers
      Render.fs      # parallax scene + HUD drawing
      Intro.fs       # 12-second intro sequence
      Program.fs     # entry point, main loop, input, state transitions
```

F# compiles files in order, so the `.fsproj` `<Compile>` order must respect dependencies:
Config -> State -> Attacks -> Phases -> Effects -> Render -> Intro -> Program.

## The spec, condensed (authoritative version is requirements.pdf)

Window 1280x720, not resizable, not fullscreen, title "Titan's Curse", 60 fps target.
All durations are real milliseconds measured by accumulating `GetFrameTime()`, never frame
counts. Keys: J/K/L parry HIGH/MID/LOW, Space = Counter, P = pause toggle, Q or window close
= quit (exit 0), R = retry on end screens.

Lanes (vertical screen bands): HIGH y in [80,280), MID [280,480), LOW [480,640).
Telegraph: red right-pointing triangle 60x40 px at x=900, vertical center of its lane
(y=180 HIGH, 380 MID, 560 LOW), shown during the windup.

Parry window: opens 200 ms before windup end, closes 100 ms after — total 300 ms.

Attacks (fixed set, nothing else exists):
- A1 Claw Swipe, HIGH, 900 ms windup
- A2 Energy Beam, MID, 900 ms
- A3 Tail Sweep, LOW, 900 ms
- A4 Double Strike, HIGH then LOW, 700 ms each, back to back, no cooldown between steps
- A5 Triple Strike, HIGH then MID then LOW, 600 ms each, back to back
- A6 Feint, lane X for first 600 ms then lane Y for final 500 ms (1100 ms total),
  X != Y, correct parry is for Y; single parry window at [tend-200, tend+100]

Only zero or one telegraph visible at a time. In A4/A5 the next step appears as soon as the
previous one resolves (its parry window closed naturally, or closed early by a parry/miss);
if a hitstop is active when the next telegraph would appear, it appears on the first frame
after the hitstop ends.

Parry success (R5.3): Resonance +1 (cap 5), telegraph cleared, parry window closed
immediately, "PARRY!" on the message line 200 ms, white flash alpha 0.6 over 150 ms,
hitstop 80 ms.
Missed parry — wrong key, or any parry key pressed while a telegraph is active but outside
its window (R5.4): lose one city block, telegraph cleared, parry window closed, "HIT!" 200 ms,
camera shake amplitude 18 px for 250 ms.
Window expires with no input (R5.5): same as a miss (lose block, "HIT!", shake).
Parry key with no telegraph active (R5.6): nothing happens at all.

Resonance Meter 0..5. At exactly 5, pressing Space triggers a Counter (R6.3):
HP -20 immediately; white flash alpha 1.0 over 250 ms; zoom-out on the foreground over the
full 1000 ms (1.0 -> 0.85 in first 250 ms, hold 500 ms, back to 1.0 in last 250 ms, centered
on 640,360); hitstop 1000 ms; Resonance reset to 0; after the 1000 ms, check HP — if <= 0 go
to victory, otherwise evaluate the phase-transition condition and run that transition if it
applies, else resume. Space below 5 does nothing.

Phases by HP: P1 100..67 uses {A1,A2,A3} cooldown 1500 ms; P2 66..34 adds A4 cooldown 1200 ms;
P3 33..1 adds A5,A6 cooldown 1000 ms. Start P1 at 100 HP. Crossing into 66-or-below triggers
the P2 transition (message "PHASE 2 -- THE TITAN AWAKENS" 1500 ms, shake amp 24 for 1500 ms,
hitstop 1500 ms); crossing into 33-or-below triggers P3 ("PHASE 3 -- FINAL STAND", same shake
and hitstop). Next attack is chosen uniformly at random from the current phase's list using
System.Random; A6's X and Y are each uniform over {HIGH,MID,LOW} with X != Y. Cooldown is
measured from when the previous attack fully resolved and does not advance while a hitstop is
active. First attack is scheduled 1500 ms after the intro ends (so t=13.5 s).

Cinematic effects (R4): camera shake offsets midground by A/3 and foreground by A, sky never
shakes, components sampled each frame uniform in [-A,A]. White flash is a fullscreen white
rect at alpha that decays linearly to 0. Hitstop freezes all sim timers (windup, parry window,
cooldown, message, phase-transition, intro) and ignores all keys except Q and P, while
rendering keeps going; measured in real wall-clock time. Zoom-out scales the foreground only.

HUD (R3): Titan HP bar (40,30)-(1240,60), filled red, empty dark grey, label "TITAN HP: N / 100".
Resonance bar (540,660)-(740,690), 5 segments split by 2px black gaps, filled segments yellow
else dark grey, label "RESONANCE" above. Three city-block icons at (40,670),(100,670),(160,670),
each 40x30 black; a destroyed one gets a 4px white X corner to corner; the first block lost is
the rightmost (x=160). Phase indicator text "PHASE n" at (1100,670) font 24 white. One message
line at y=100, empty by default, used by R5.3/R5.4/R5.5/R7.2/R7.3, centered, white, font 32.
HUD draws after the foreground so it is never occluded.

Intro (R2): 12.0 s total, deterministic, seven phases — (1) 0-1 s black; (2) 1-3 s
"37 SECONDS TO IMPACT" centered white font 40; (3) 3-5 s HUD outline in dark cyan, no Titan/mech;
(4) 5-7 s + sky gradient and city silhouette; (5) 7-9.5 s + mech and Titan, Titan y-offset
lerps +200 -> 0 (rising); (6) 9.5-11 s + "BRACE" centered red font 64 + one static HIGH telegraph;
(7) 11-12 s full battle HUD, no "BRACE". Only Q is accepted during intro. After the intro the
first attack is scheduled at the 1500 ms cooldown (t=13.5 s).

Win/Loss/Restart (R9): win at HP <= 0 — freeze, victory screen draws final frame + white flash
800 ms (alpha 1.0) + "VICTORY" centered y=300 white font 96 + "Press R to Retry, Q to Quit"
y=420 white font 28. Loss at city blocks = 0 — freeze, defeat screen draws final frame +
translucent black overlay alpha 0.7 + "DEFEAT" y=300 red font 96 + the same retry/quit line.
R restarts from the very beginning of the intro with all state reset; Q quits; other keys
ignored on end screens.

Pause (R8): P toggles pause during gameplay; all sim timers freeze; render the last frame plus
a translucent black overlay alpha 0.5 and "PAUSED -- Press P to Resume" centered font 48;
J/K/L/Space/R ignored while paused; P resumes from the same values; Q quits.

Visual style (Section 2): three parallax layers drawn back to front — static red->black
vertical sky gradient; midground row of black city-silhouette rectangles of varying heights;
foreground mech (left, smaller) and Titan (right, ~4x mech height) as solid black silhouettes
built only from filled rectangles, triangles, circles. No 3D, no image/texture/font files —
draw everything with DrawRectangle/DrawCircle/DrawTriangle/DrawRectangleGradientV/DrawText and
the default Raylib font.

Out of scope (Section 6): no audio (never call InitAudioDevice), no mouse/gamepad/touch,
no save/load, no difficulty options (constants fixed in Config.fs), one boss only, no external
asset files, no 3D, no network, English-only text.

## How to work — process

Work in small, verifiable steps and keep a running checklist in `PROGRESS.md` at the repo
root (create it if missing). After each step, tick the box and commit. This is what makes
the work resumable: if a session is interrupted, the next session reads `PROGRESS.md` and
continues from the first unchecked item.

The checklist (mirror this into PROGRESS.md on first run, then maintain it):

- [ ] 0. Repo scaffolding: .gitignore (bin/, obj/), solution/project files, README skeleton,
         PROGRESS.md, confirm requirements.pdf is committed.
- [ ] 1. Config.fs — every numeric constant from the spec, named clearly, no logic.
- [ ] 2. State.fs — types for game phase/mode, attack-in-progress, effect timers, run state.
- [ ] 3. Attacks.fs — A1..A6 data and the lane sequences; pure functions only.
- [ ] 4. A minimal Program.fs that opens the window, runs the loop at 60 fps, clears to a
         color, and quits on Q / window close. Build and run to confirm the window appears.
- [ ] 5. Render.fs — parallax scene (sky, midground, foreground silhouettes) and the full HUD.
- [ ] 6. Intro.fs — the 7-phase, 12.0 s intro driven by an accumulated timer.
- [ ] 7. Effects.fs — camera shake, white flash, hitstop, zoom-out, each a small timer/state.
- [ ] 8. Parry core — telegraph lifecycle, parry window, J/K/L handling, PARRY!/HIT!, blocks.
- [ ] 9. Resonance + Counter — meter, Space, the full R6.3 sequence including post-HP check.
- [ ] 10. Phases — scheduling with cooldown, RNG attack selection, P2/P3 transitions.
- [ ] 11. Multi-step attacks A4/A5 and the A6 feint, with the resolve/hitstop ordering.
- [ ] 12. Pause (P) and Win/Loss/Restart (R9) screens and the R reset.
- [ ] 13. Full pass against R1.1..R9.3: read each requirement, confirm the code does exactly
          that, fix mismatches. Then run all 17 acceptance tests T1..T17 by hand.
- [ ] 14. README.md (build/run, controls, the required LLM-use section), final cleanup,
          comment/commit-message audit for the authorship rules above.

Commit after each item with a short factual message. Don't batch everything into one commit.

## Self-verification — do this continuously, not just at the end

After finishing any item, run these checks before moving on, and again as a full sweep at
step 13:

1. **Build clean**: `dotnet build` with no errors and no warnings you introduced. Treat new
   warnings as something to fix, not ignore.
2. **Spec match**: open `requirements.pdf`, find the requirement(s) the item covers, and read
   them word for word against your code. The numbers must match exactly — 200 ms is 200 ms,
   x=900 is 900, alpha 0.6 is 0.6. A close-but-wrong constant is a real defect here because
   the grade is faithfulness to the proposal.
3. **No accidental scope**: you have not added anything the spec doesn't mention (no audio,
   no menus, no extra keys, no settings). If you're tempted to add something, don't.
4. **Authorship/AI-tell sweep**: scan the diff for over-commenting, banner comments, emoji,
   changelog-style commit messages, and any phrasing that sounds generated. Rewrite anything
   that fails. Ask yourself: would a CS student plausibly have written this comment? If not,
   delete it.
5. **Runs**: actually run the game (`dotnet run --project src/TitansCurse`) and exercise the
   feature you just added. Timing-sensitive things (parry window, intro durations) should feel
   right and match the spec's milliseconds.

Keep a short note at the bottom of PROGRESS.md of anything you were unsure about or any place
where the spec was ambiguous and you made a judgement call, so it can be reviewed later. The
README's change-log section will need these if any requirement ended up adjusted.

## When a session resumes ("continue")

1. Read this file.
2. Read PROGRESS.md and find the first unchecked item.
3. Run `git log --oneline -10` and `git status` to see where things actually stand (the code is
   the truth, not just the checklist — reconcile them if they disagree).
4. `dotnet build` to confirm the current state compiles before adding to it.
5. Resume from that item. Don't redo completed, committed work.

## README requirements (step 14)

The README must let a reviewer on a clean machine build and run the game from its instructions
alone (this is a graded item). Include, in plain prose and short steps:
- one-paragraph description of the game and the controls (J/K/L parry by lane, Space counter
  when the meter is full, P pause, Q quit, R retry),
- prerequisites: .NET 10 SDK; note that `dotnet run` restores Raylib-cs automatically; the
  Linux desktop-library note (libgl1, libx11-6, libxrandr2, libxcursor1, libxinerama1, libxi6),
- exact build/run commands,
- a short "Use of Large Language Models" section as required by the spec Section 7: state
  plainly that an LLM was used, for what (e.g. scaffolding, drafting boilerplate, checking the
  spec), what had to be reprompted or fixed by hand, and the main thing it got wrong. Keep it
  honest and specific, a few sentences, written in the author's own voice — not a generated
  blurb.
- a change-log section only if any requirement was adjusted from the proposal, with the
  concrete reason for each change (per spec 4.2). If nothing changed, a one-line "No changes
  from the proposal." is correct.

Do not over-format the README. No badges, no emoji, no large headers everywhere. It should
look like a student wrote a clear, ordinary README.
