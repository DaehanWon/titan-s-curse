# Titan's Curse

Titan's Curse is a single-player boss-fight game where you pilot a mech defending a city against a massive Titan. Watch for the Titan's red telegraph triangles in one of three lanes and press J, K, or L to parry at the exact right moment. Successful parries fill your resonance meter, which you can spend with Space to launch a counter-strike when full. Press P to pause, Q to quit, and R to retry on the end screen.

## Prerequisites

- .NET 10 SDK (https://dotnet.microsoft.com/download)
- Running `dotnet run` restores Raylib-cs automatically via NuGet — no separate install.
- Linux only: the following system libraries must be present (already installed on most desktop distributions):
  `sudo apt install libgl1 libx11-6 libxrandr2 libxcursor1 libxinerama1 libxi6`

## Build and Run

    git clone <repo URL>
    cd titan-s-curse
    dotnet run --project src/TitansCurse

The window opens at 1280x720. The game begins with a 12-second intro sequence.

## Controls

  J — parry HIGH lane
  K — parry MID lane
  L — parry LOW lane
  Space — Counter strike (requires full Resonance meter)
  P — pause / resume
  Q — quit
  R — retry (on end screen)

## Changes from Proposal

- Visual timing hints ("WAIT...", progress bar, bright flash, and "NOW!") were added to the attack telegraphs, and a "TOO EARLY!" feedback message was added for premature key presses. In the original proposal, the telegraph provided no visible indication of when the 300ms parry window actually opened, making the game unplayable for human reaction times. Adding these cues was necessary for the game to be playable and for the requirements to be properly testable.
- The parry window was expanded from 300ms to 700ms. The original 300ms window combined with the visual latency of the Raylib rendering made the game excessively difficult for most players to successfully parry, preventing them from interacting with the resonance and counter-strike mechanics.
- The HUD city blocks were changed from black fill to dark grey fill with red crosses to improve visibility against the dark background, as the original black fill made them indistinguishable from the background.
- The cinematic intro sequence was updated to display the game title "TITAN'S CURSE" and render the actual game HUD immediately rather than a confusing wireframe box outline, preventing players from mistakenly thinking the UI was broken.
- The message-display timer now runs on real wall-clock time during hitstops rather than freezing, because freezing caused the phase-transition banner to share its duration with the hitstop in a confusing way. The player-visible behaviour is unchanged.

## Use of Large Language Models

I used an LLM to help with this project, primarily for scaffolding the project layout, drafting boilerplate constants, and generating repetitive Raylib draw calls. Later in development, I also heavily utilized the LLM to rapidly iterate on the game's accessibility—tweaking the parry timing windows, modifying HUD colors for better visibility, and adding the cinematic title screen. 

I still had to fix a fair amount by hand; for instance, the Raylib-cs binding returns its own `CBool` from calls like `IsKeyPressed`, which F# does not implicitly accept as an `if` condition, requiring manual wrapping. The main thing the LLM could not do correctly initially was the timing model: it kept reaching for frame counts instead of measuring everything in real milliseconds accumulated from `GetFrameTime()`, so I had to rework the windup, parry-window, and cooldown logic manually to match the spec before using it again to widen those windows.
