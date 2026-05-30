module Intro

open Raylib_cs
open State

let private titanYOffset t =
    if t <= Config.introPhase4End then Config.titanRiseStartY
    elif t >= Config.introPhase5End then Config.titanRiseFinalY
    else
        let frac = (t - Config.introPhase4End) / (Config.introPhase5End - Config.introPhase4End)
        Config.titanRiseStartY * (1.0f - frac)

let private titanEyesOn t =
    // eyes light once the Titan is at least halfway up
    let half = Config.introPhase4End + (Config.introPhase5End - Config.introPhase4End) * 0.5f
    t >= half

let draw (s: GameState) =
    let t = s.IntroTime
    if t < Config.introPhase1End then
        ()
    elif t < Config.introPhase2End then
        Render.centeredText "37 SECONDS TO IMPACT" 340 40 Color.White
    elif t < Config.introPhase3End then
        Render.drawHudOutline ()
        Render.drawLaneGuides 1.0f
        Render.drawLaneLabels 1.0f 0.0f
    elif t < Config.introPhase4End then
        Render.drawSky ()
        Render.drawHorizonGlow 1.0f
        Render.drawCity 0 0
        Render.drawHudOutline ()
        Render.drawLaneGuides 1.0f
        Render.drawLaneLabels 1.0f 0.0f
    elif t < Config.introPhase5End then
        Render.drawSky ()
        Render.drawHorizonGlow 1.0f
        Render.drawCity 0 0
        let eyes = if titanEyesOn t then 1.0f else 0.0f
        Render.drawForeground noEffects (titanYOffset t) eyes 1.0f
        Render.drawHudOutline ()
        Render.drawLaneGuides 1.0f
        Render.drawLaneLabels 1.0f 0.0f
    elif t < Config.introPhase6End then
        Render.drawSky ()
        Render.drawHorizonGlow 1.0f
        Render.drawCity 0 0
        Render.drawForeground noEffects 0.0f 1.0f 1.0f
        Render.drawHudOutline ()
        Render.drawLaneGuides 1.0f
        Render.drawLaneLabels 1.0f 1.0f
        Render.drawTelegraphStatic High 1.0f
        Render.centeredText "BRACE" 328 64 Color.Red
    else
        Render.drawSky ()
        Render.drawHorizonGlow 1.0f
        Render.drawCity 0 0
        Render.drawForeground noEffects 0.0f 1.0f 1.0f
        Render.drawHud s
