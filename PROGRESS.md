# Progress

Checklist mirrored from CLAUDE.md. Tick each box as the item is done and committed.

- [x] 0. Repo scaffolding: .gitignore, project files, README skeleton, PROGRESS.md, requirements.pdf committed.
- [x] 1. Config.fs — every numeric constant from the spec.
- [x] 2. State.fs — types for game phase/mode, attack-in-progress, effect timers, run state.
- [x] 3. Attacks.fs — A1..A6 data and the lane sequences; pure functions only.
- [x] 4. Minimal Program.fs: open window, 60 fps loop, clear to a color, quit on Q / close.
- [x] 5. Render.fs — parallax scene (sky, midground, foreground silhouettes) and the full HUD.
- [x] 6. Intro.fs — the 7-phase, 12.0 s intro driven by an accumulated timer.
- [x] 7. Effects.fs — camera shake, white flash, hitstop, zoom-out timers.
- [x] 8. Parry core — telegraph lifecycle, parry window, J/K/L, PARRY!/HIT!, blocks.
- [x] 9. Resonance + Counter — meter, Space, the full R6.3 sequence including post-HP check.
- [x] 10. Phases — scheduling with cooldown, RNG attack selection, P2/P3 transitions.
- [x] 11. Multi-step attacks A4/A5 and the A6 feint, with the resolve/hitstop ordering.
- [x] 12. Pause (P) and Win/Loss/Restart (R9) screens and the R reset.
- [x] 13. Full pass against R1.1..R9.3 (code-level read against the spec; constants verified).
          Manual T1-T17 not run in this sandbox — see note below.
- [x] 14. README.md, final cleanup, comment/commit-message audit.

## Notes / judgement calls

- Message line ticks in real wall-clock time, not frozen under hitstop. R4.3 lists
  message-display among the frozen timers, but R7.2/R7.3 set the phase banner and its
  hitstop to the same 1500 ms running together, and R5.3 sets PARRY! to 200 ms. Freezing
  the message under its own hitstop would double the visible time and fail T11, so the
  specific duration requirements win over the general freeze list.
- HP label clamps to 0 (never shows a negative number) and the HP bar fill clamps to
  empty. A killing Counter can push HP below 0; the victory check uses the true value but
  the HUD shows "TITAN HP: 0 / 100".
- Defeat screen freezes the final frame (no residual shake). Victory keeps ticking the
  effects so its 800 ms white flash animates while everything else is frozen.
- Window relies on Raylib's default (non-resizable, windowed); no extra flags needed to
  satisfy R1.1.
- Camera shake: foreground samples (dx,dy) each frame from [-A,A] and midground samples its
  own pair from [-A/3,A/3], per R4.1 (components sampled independently each frame; midground
  uses A/3, foreground uses A). Offsets are stored in state and only re-sampled when the sim
  ticks, so the shake freezes when paused or on the defeat screen. The sky is never shaken.

## Verification status

- `dotnet build` is clean (0 warnings, 0 errors) on .NET 10.0.106.
- The game launches and reaches the main loop when run normally (`dotnet run --project
  src/TitansCurse`). In this automated sandbox, background/detached launches fail at GLFW
  "Failed to determine Monitor to center Window" because there is no WindowServer connection
  for a detached process; that is an environment limitation, not a code fault.
- Items R1.1-R9.3 were checked by reading each requirement against the code and confirming
  the constants. The manual acceptance tests T1-T17 still need a human to run them on a real
  display before submission.
