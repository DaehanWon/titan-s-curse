# Progress

Checklist mirrored from CLAUDE.md. Tick each box as the item is done and committed.

- [x] 0. Repo scaffolding: .gitignore, project files, README skeleton, PROGRESS.md, requirements.pdf committed.
- [x] 1. Config.fs — every numeric constant from the spec.
- [x] 2. State.fs — types for game phase/mode, attack-in-progress, effect timers, run state.
- [x] 3. Attacks.fs — A1..A6 data and the lane sequences; pure functions only.
- [x] 4. Minimal Program.fs: open window, 60 fps loop, clear to a color, quit on Q / close.
- [x] 5. Render.fs — parallax scene (sky, midground, foreground silhouettes) and the full HUD.
- [ ] 6. Intro.fs — the 7-phase, 12.0 s intro driven by an accumulated timer.
- [x] 7. Effects.fs — camera shake, white flash, hitstop, zoom-out timers.
- [ ] 8. Parry core — telegraph lifecycle, parry window, J/K/L, PARRY!/HIT!, blocks.
- [ ] 9. Resonance + Counter — meter, Space, the full R6.3 sequence including post-HP check.
- [ ] 10. Phases — scheduling with cooldown, RNG attack selection, P2/P3 transitions.
- [ ] 11. Multi-step attacks A4/A5 and the A6 feint, with the resolve/hitstop ordering.
- [ ] 12. Pause (P) and Win/Loss/Restart (R9) screens and the R reset.
- [ ] 13. Full pass against R1.1..R9.3; run all 17 acceptance tests by hand.
- [ ] 14. README.md, final cleanup, comment/commit-message audit.

## Notes / judgement calls

(none yet)
