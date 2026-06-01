module Intro

open System
open Raylib_cs
open State

let private titanYOffset t =
    if t <= Config.introPhase4End then Config.titanRiseStartY
    elif t >= Config.introPhase5End then Config.titanRiseFinalY
    else
        let frac = (t - Config.introPhase4End) / (Config.introPhase5End - Config.introPhase4End)
        Config.titanRiseStartY * (1.0f - frac)

// 0 -> 1 ramp from a to b
let private ramp (a: float32) (b: float32) (t: float32) =
    if t <= a then 0.0f
    elif t >= b then 1.0f
    else (t - a) / (b - a)

let private rumbleRng = Random(919)

// Title block above "37 SECONDS TO IMPACT"
let private drawTitleBlock (alpha: float32) =
    if alpha > 0.0f then
        let dim = Raylib.Fade(Color(170uy, 170uy, 170uy, 255uy), alpha)
        Render.centeredText "O L Y M P U S   H A S   F A L L E N" 200 22 dim
        Render.centeredText "A T L A S   W A L K S   A G A I N"  232 22 dim

let private drawTutorialLines (alpha: float32) =
    if alpha > 0.0f then
        let dim = Raylib.Fade(Color(170uy, 185uy, 200uy, 255uy), alpha)
        Render.centeredText "Parry the Titan's attacks: J for HIGH, K for MID, L for LOW." 410 18 dim
        Render.centeredText "Five parries fill RESONANCE. Spend it with SPACE to strike back." 446 18 dim
        Render.centeredText "Three city blocks. Three mistakes." 482 18 dim

// Tutorial alpha across the whole intro: fade in over the first 400 ms of
// Phase 2, hold through Phases 2-5, fade out across Phase 6, gone in Phase 7.
let private tutorialAlpha (t: float32) =
    if t < Config.introPhase1End then 0.0f
    elif t < Config.introPhase1End + 400.0f then
        (t - Config.introPhase1End) / 400.0f
    elif t < Config.introPhase5End then 1.0f
    elif t < Config.introPhase6End then
        1.0f - (t - Config.introPhase5End) / (Config.introPhase6End - Config.introPhase5End)
    else 0.0f

// Phase-5 narrative beat at ~t=8.5 s, fading in then out by 9.5 s.
let private drawRisingLine (t: float32) =
    if t >= 8400.0f && t < Config.introPhase5End then
        let into = t - 8400.0f
        let total = Config.introPhase5End - 8400.0f
        let fadeIn = min 1.0f (into / 400.0f)
        let fadeOut = min 1.0f ((total - into) / 400.0f)
        let a = fadeIn * fadeOut
        Render.centeredText "He has come for what is left." 120 20
            (Raylib.Fade(Color(200uy, 80uy, 70uy, 255uy), a))

let draw (s: GameState) =
    let t = s.IntroTime

    // Phase 1 (0-1s): black, but red vignette starts ramping at ~0.7s
    if t < Config.introPhase1End then
        let v = ramp 700.0f Config.introPhase1End t * 0.6f
        Render.drawRedVignette v

    // Phase 2 (1-3s): vignette + scanlines + title + 37 SECONDS + tutorial
    elif t < Config.introPhase2End then
        let into = t - Config.introPhase1End
        let scan = ramp 0.0f 600.0f into
        Render.drawRedVignette (0.6f + 0.1f * scan)
        Render.drawScanlines scan
        let titleA = ramp 0.0f 700.0f into
        drawTitleBlock titleA
        Render.centeredText "37 SECONDS TO IMPACT" 340 40 Color.White
        drawTutorialLines (tutorialAlpha t)

    // Phase 3 (3-5s): HUD wireframe fades in element-by-element + lane bands fade in
    elif t < Config.introPhase3End then
        let into = t - Config.introPhase2End
        Render.drawRedVignette 0.5f
        let a1 = ramp 0.0f   400.0f  into
        let a2 = ramp 350.0f 800.0f  into
        let a3 = ramp 700.0f 1200.0f into
        let a4 = ramp 1100.0f 1600.0f into
        let bands = ramp 200.0f 1500.0f into
        Render.drawLaneBands bands None false
        Render.drawLaneGuides bands
        Render.drawLaneLabels bands None false
        Render.drawStagedHudOutline a1 a2 a3 a4
        drawTutorialLines (tutorialAlpha t)

    // Phase 4 (5-7s): sky + city fade in from black
    elif t < Config.introPhase4End then
        let into = t - Config.introPhase3End
        let envAlpha = ramp 0.0f 1500.0f into
        Render.drawSky ()
        Render.drawHorizonGlow envAlpha
        Render.drawCity 0 0
        Render.drawDim (1.0f - envAlpha)
        Render.drawLaneBands 1.0f None false
        Render.drawLaneGuides 1.0f
        Render.drawLaneLabels 1.0f None false
        Render.drawHudOutline ()
        drawTutorialLines (tutorialAlpha t)

    // Phase 5 (7-9.5s): mech + rising Titan with rumble
    elif t < Config.introPhase5End then
        let yOff = titanYOffset t
        let halfway = Config.introPhase4End + (Config.introPhase5End - Config.introPhase4End) * 0.5f
        let eyes =
            if t >= halfway then ramp halfway Config.introPhase5End t
            else 0.0f
        Render.drawSky ()
        Render.drawHorizonGlow 1.0f
        Render.drawCity 0 0
        let rx = float32 (rumbleRng.NextDouble() * 2.0 - 1.0) * 3.5f
        let ry = float32 (rumbleRng.NextDouble() * 2.0 - 1.0) * 3.5f
        let rumble = { noEffects with ShakeFx = rx; ShakeFy = ry }
        Render.drawForeground rumble yOff 1.0f eyes eyes 0.9f 0.0f
        Render.drawLaneBands 1.0f None false
        Render.drawLaneGuides 1.0f
        Render.drawLaneLabels 1.0f None false
        Render.drawHudOutline ()
        drawTutorialLines (tutorialAlpha t)
        drawRisingLine t

    // Phase 6 (9.5-11s): BRACE + static HIGH telegraph, both pulsing
    elif t < Config.introPhase6End then
        Render.drawSky ()
        Render.drawHorizonGlow 1.0f
        Render.drawCity 0 0
        Render.drawForeground noEffects 0.0f 1.0f 1.0f 1.0f 0.9f 0.0f
        Render.drawLaneBands 1.0f (Some High) false
        Render.drawLaneGuides 1.0f
        Render.drawLaneLabels 1.0f (Some High) false
        Render.drawHudOutline ()
        let cycle = float (t - Config.introPhase5End) / 1000.0
        let pulse = 0.5 + 0.5 * sin (2.0 * Math.PI * cycle / 0.6) |> float32
        let triAlpha = 0.55f + 0.45f * pulse
        Render.drawTelegraphStatic High triAlpha
        let braceAlpha = 0.8f + 0.2f * pulse
        Render.centeredText "BRACE" 328 64 (Raylib.Fade(Color.Red, braceAlpha))
        drawTutorialLines (tutorialAlpha t)

    // Phase 7 (11-12s): live HUD, no BRACE, no tutorial text
    else
        Render.drawSky ()
        Render.drawHorizonGlow 1.0f
        Render.drawCity 0 0
        Render.drawForeground noEffects 0.0f 1.0f 1.0f 1.0f 0.9f 0.0f
        Render.drawLaneBands 1.0f None false
        Render.drawLaneGuides 1.0f
        Render.drawHud s

    // Draw INTRO banner during the entire intro so the user knows they are in a cutscene
    let introAlpha = 0.6f + 0.4f * float32 (sin (2.0 * Math.PI * (float t / 1000.0) / 1.0))
    Render.centeredText "CINEMATIC INTRO - PLEASE WAIT..." 60 28 (Raylib.Fade(Color.Yellow, introAlpha))
