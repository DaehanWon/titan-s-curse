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

let draw (s: GameState) =
    let t = s.IntroTime

    // Phase 1 (0-1s): black, but red vignette starts ramping at ~0.7s
    if t < Config.introPhase1End then
        let v = ramp 700.0f Config.introPhase1End t * 0.6f
        Render.drawRedVignette v

    // Phase 2 (1-3s): "37 SECONDS TO IMPACT" plus scanlines + tutorial lines
    elif t < Config.introPhase2End then
        let into = t - Config.introPhase1End
        let scan = (ramp 0.0f 600.0f into)
        Render.drawRedVignette (0.6f + 0.1f * scan)
        Render.drawScanlines scan
        Render.centeredText "37 SECONDS TO IMPACT" 270 40 Color.White
        let tipsAlpha = ramp 600.0f 1400.0f into
        if tipsAlpha > 0.0f then
            let dim = Raylib.Fade(Color(190uy, 190uy, 190uy, 255uy), tipsAlpha)
            Render.centeredText "Parry the Titan's attacks: J for HIGH, K for MID, L for LOW." 350 18 dim
            Render.centeredText "Five parries fill RESONANCE. Spend it with SPACE to strike back." 378 18 dim
            Render.centeredText "Three city blocks. Three mistakes." 406 18 dim

    // Phase 3 (3-5s): HUD wireframe fades in element-by-element, lane guides too
    elif t < Config.introPhase3End then
        let into = t - Config.introPhase2End
        Render.drawRedVignette 0.5f
        let a1 = ramp 0.0f   400.0f  into
        let a2 = ramp 350.0f 800.0f  into
        let a3 = ramp 700.0f 1200.0f into
        let a4 = ramp 1100.0f 1600.0f into
        Render.drawStagedHudOutline a1 a2 a3 a4
        let lanesAlpha = ramp 200.0f 1500.0f into
        Render.drawLaneGuides lanesAlpha
        Render.drawLaneLabels lanesAlpha 0.0f

    // Phase 4 (5-7s): sky + city fade in from black
    elif t < Config.introPhase4End then
        let into = t - Config.introPhase3End
        let envAlpha = ramp 0.0f 1500.0f into
        Render.drawSky ()
        Render.drawHorizonGlow envAlpha
        Render.drawCity 0 0
        // fade-from-black overlay
        Render.drawDim (1.0f - envAlpha)
        Render.drawHudOutline ()
        Render.drawLaneGuides 1.0f
        Render.drawLaneLabels 1.0f 0.0f

    // Phase 5 (7-9.5s): mech + rising Titan, low-amp ground rumble on foreground
    elif t < Config.introPhase5End then
        let yOff = titanYOffset t
        let halfway = Config.introPhase4End + (Config.introPhase5End - Config.introPhase4End) * 0.5f
        let eyes =
            if t >= halfway then
                let p = ramp halfway Config.introPhase5End t
                p
            else 0.0f
        Render.drawSky ()
        Render.drawHorizonGlow 1.0f
        Render.drawCity 0 0
        // 3-4 px rumble applied to the foreground transform only, via the shake fields
        let rx = float32 (rumbleRng.NextDouble() * 2.0 - 1.0) * 3.5f
        let ry = float32 (rumbleRng.NextDouble() * 2.0 - 1.0) * 3.5f
        let rumble = { noEffects with ShakeFx = rx; ShakeFy = ry }
        Render.drawForeground rumble yOff eyes 1.0f
        Render.drawHudOutline ()
        Render.drawLaneGuides 1.0f
        Render.drawLaneLabels 1.0f 0.0f

    // Phase 6 (9.5-11s): "BRACE" + static HIGH telegraph, both pulsing
    elif t < Config.introPhase6End then
        Render.drawSky ()
        Render.drawHorizonGlow 1.0f
        Render.drawCity 0 0
        Render.drawForeground noEffects 0.0f 1.0f 1.0f
        Render.drawHudOutline ()
        Render.drawLaneGuides 1.0f
        Render.drawLaneLabels 1.0f 1.0f
        let cycle = float (t - Config.introPhase5End) / 1000.0
        let pulse = 0.5 + 0.5 * sin (2.0 * Math.PI * cycle / 0.6) |> float32
        let triAlpha = 0.55f + 0.45f * pulse
        Render.drawTelegraphStatic High triAlpha
        let braceAlpha = 0.8f + 0.2f * pulse
        Render.centeredText "BRACE" 328 64 (Raylib.Fade(Color.Red, braceAlpha))

    // Phase 7 (11-12s): live HUD numbers, no BRACE
    else
        Render.drawSky ()
        Render.drawHorizonGlow 1.0f
        Render.drawCity 0 0
        Render.drawForeground noEffects 0.0f 1.0f 1.0f
        Render.drawHud s
