module Intro

open Raylib_cs
open State

let private titanYOffset t =
    if t <= Config.introPhase4End then Config.titanRiseStartY
    elif t >= Config.introPhase5End then Config.titanRiseFinalY
    else
        let frac = (t - Config.introPhase4End) / (Config.introPhase5End - Config.introPhase4End)
        Config.titanRiseStartY * (1.0f - frac)

let draw (s: GameState) =
    let t = s.IntroTime
    if t < Config.introPhase1End then
        ()
    elif t < Config.introPhase2End then
        Render.centeredText "37 SECONDS TO IMPACT" 340 40 Color.White
    elif t < Config.introPhase3End then
        Render.drawHudOutline ()
    elif t < Config.introPhase4End then
        Render.drawSky ()
        Render.drawCity 0 0
        Render.drawHudOutline ()
    elif t < Config.introPhase5End then
        Render.drawSky ()
        Render.drawCity 0 0
        Render.drawForeground noEffects (titanYOffset t)
        Render.drawHudOutline ()
    elif t < Config.introPhase6End then
        Render.drawSky ()
        Render.drawCity 0 0
        Render.drawForeground noEffects 0.0f
        Render.drawHudOutline ()
        Render.drawTelegraph High
        Render.centeredText "BRACE" 328 64 Color.Red
    else
        Render.drawSky ()
        Render.drawCity 0 0
        Render.drawForeground noEffects 0.0f
        Render.drawHud s
