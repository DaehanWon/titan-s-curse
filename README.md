# Titan's Curse

A single-player boss-fight game written in F# on .NET 10 using Raylib-cs. You
pilot a mech defending a city against the Titan. The Titan telegraphs attacks in
three lanes (high, mid, low) with a red triangle; you parry by pressing the key
for that lane inside a short timing window. Successful parries fill the resonance
meter, and when it is full you can spend it on a counter that damages the Titan.
Lose all three city blocks and you lose; bring the Titan's HP to zero and you win.

## Controls

- J / K / L — parry high / mid / low
- Space — counter (only when the resonance meter is full)
- P — pause / resume
- R — retry, on the victory or defeat screen
- Q or closing the window — quit

## Prerequisites

- .NET 10 SDK.
- The first `dotnet run` restores the Raylib-cs package from nuget.org and copies
  the right native library out of it, so there is no separate raylib install on
  Windows or macOS.
- On a minimal Linux desktop you may need the usual GL/X11 shared libraries:
  libgl1, libx11-6, libxrandr2, libxcursor1, libxinerama1, libxi6. They are
  already present on any normal GUI install. The game needs a real display; it
  will not run on a headless server or a plain SSH session.

## Build and run

    dotnet run --project src/TitansCurse

To build without running:

    dotnet build src/TitansCurse

## Use of Large Language Models

I used an LLM to help with this project. It was useful for scaffolding the
project layout, drafting boilerplate (the Config constants, the record types in
State.fs, repetitive Raylib draw calls), and as a second pair of eyes when I read
the requirements back against the code. I still had to fix a fair amount by hand.
The Raylib-cs binding returns its own `CBool` from calls like `IsKeyPressed` and
`WindowShouldClose`, which F# does not implicitly accept as an `if` condition, so
I had to wrap those instead of using them directly the way the suggested code did.
The thing it got most wrong was the timing model: it kept reaching for frame
counts, and the spec is explicit that everything is measured in real milliseconds
accumulated from `GetFrameTime()`, so I reworked the windup, parry-window, and
cooldown logic to match. I also had to sort out the interaction between hitstop
and the message line myself (see the change note below).

## Change note

No requirement values were changed from the proposal. One interpretation is worth
flagging: R4.3 lists the message-display timer among the timers frozen during a
hitstop, but R7.2/R7.3 set the phase-transition banner and its hitstop to the same
1500 ms, triggered together, and camera-shake duration is not in R4.3's frozen
list. If the banner timer froze during its own hitstop, the banner would only
start counting down after the hitstop ended and would linger on screen for 1500 ms
past the shake. To keep the banner and the shake on screen for the one shared
1500 ms the spec describes, the message line counts down in real time. The only
visible side effect is that the 200 ms "PARRY!" message spans its 200 ms plus the
80 ms parry hitstop in wall-clock terms, which is not noticeable in play.
