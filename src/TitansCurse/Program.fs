module Program

open Raylib_cs
open State

// Raylib's IsKeyPressed returns CBool; F# won't implicitly use it as an if-condition.
let keyHit (k: KeyboardKey) : bool = Raylib.IsKeyPressed k

// Separate from the gameplay RNG so camera-shake sampling never shifts attack picks.
let private shakeRng = System.Random()

// Set to true after the player's first J/K/L press; the tutorial hint never shows again.
let mutable private shownFirstAttackHint = false

let private phaseFor hp =
    if hp <= Config.phase3Threshold then 3
    elif hp <= Config.phase2Threshold then 2
    else 1

let private resolveStep (a: ActiveAttack) (s: GameState) =
    if Attacks.isLastStep a then
        { s with Attack = None; PendingAttack = None; Cooldown = Phases.cooldownFor s.Phase }
    else
        let next = { a with StepIndex = a.StepIndex + 1; Elapsed = 0.0f }
        { s with Attack = None; PendingAttack = Some next }

let private parrySuccess (a: ActiveAttack) (s: GameState) =
    let withFlash = Effects.triggerFlash s.Effects Config.parryFlashAlpha Config.parryFlashDuration
    let eff = Effects.triggerHitstop withFlash Config.parryHitstop
    { s with
        Resonance = min Config.resonanceMax (s.Resonance + 1)
        MessageText = "PARRY!"
        MessageTime = Config.parryMessageDuration
        Effects = eff
        ParryFx = 0.0f }
    |> resolveStep a

let private registerMiss (a: ActiveAttack) (s: GameState) (isEarly: bool) =
    let blocks = s.CityBlocks - 1
    let correct = Attacks.parryLane a
    let msg = if isEarly then "TOO EARLY!" else "HIT!"
    let resolved =
        { s with
            CityBlocks = blocks
            MessageText = msg
            MessageTime = Config.missMessageDuration
            Effects = Effects.triggerShake s.Effects Config.missShakeAmplitude Config.missShakeDuration
            MissLane = Some correct
            MissLaneTime = Config.missShakeDuration }
        |> resolveStep a
    if blocks <= 0 then { resolved with Mode = Defeat } else resolved

let private triggerCounter (s: GameState) =
    let e1 = Effects.triggerFlash s.Effects Config.counterFlashAlpha Config.counterFlashDuration
    let e2 = Effects.triggerCounterZoom e1
    let e3 = Effects.triggerHitstop e2 Config.counterHitstop
    { s with
        Hp = s.Hp - Config.counterDamage
        Resonance = 0
        AfterCounter = true
        Effects = e3 }

let private enterVictory (s: GameState) =
    { s with
        Mode = Victory
        Effects = Effects.triggerFlash s.Effects Config.victoryFlashAlpha Config.victoryFlashDuration }

let private startTransition newPhase (s: GameState) =
    let msg =
        if newPhase = 2 then "PHASE 2 -- THE TITAN AWAKENS"
        else "PHASE 3 -- FINAL STAND"
    let shaken = Effects.triggerShake s.Effects Config.phaseTransitionShakeAmplitude Config.phaseTransitionMessageDuration
    let red = Effects.triggerRedFlash shaken 0.4f 200.0f
    let eff = Effects.triggerHitstop red Config.phaseTransitionHitstop
    { s with
        Phase = newPhase
        MessageText = msg
        MessageTime = Config.phaseTransitionMessageDuration
        Effects = eff }

let private updatePlaying dt (s0: GameState) =
    let wasHitstop = Effects.hitstopActive s0.Effects
    let simDt = if wasHitstop then 0.0f else dt
    let eff = Effects.tick shakeRng s0.Effects dt
    let hitstopJustEnded = wasHitstop && not (Effects.hitstopActive eff)
    let s1 = { s0 with Effects = eff }

    // Message line counts down in real time, not sim time: the phase banner and
    // its hitstop are both 1500 ms and meant to run together, so freezing the
    // message under hitstop would make it linger for double its stated duration.
    let s2 =
        let mtRem = if s1.MessageTime > 0.0f then max 0.0f (s1.MessageTime - dt) else 0.0f
        let msgText = if mtRem <= 0.0f then "" else s1.MessageText
        let mlRem = if s1.MissLaneTime > 0.0f then max 0.0f (s1.MissLaneTime - dt) else 0.0f
        let mlLane = if mlRem <= 0.0f then None else s1.MissLane
        { s1 with
            MessageTime = mtRem
            MessageText = msgText
            MissLaneTime = mlRem
            MissLane = mlLane
            ParryFx = s1.ParryFx + dt }

    let s3 =
        if hitstopJustEnded && s2.AfterCounter then
            let s = { s2 with AfterCounter = false }
            if s.Hp <= 0 then enterVictory s
            else
                let np = phaseFor s.Hp
                if np > s.Phase then startTransition np s else s
        else s2

    if simDt <= 0.0f || s3.Mode <> Playing then s3
    else
        let pressedLane =
            if keyHit KeyboardKey.J then Some High
            elif keyHit KeyboardKey.K then Some Mid
            elif keyHit KeyboardKey.L then Some Low
            else None

        if pressedLane.IsSome && not shownFirstAttackHint then
            shownFirstAttackHint <- true

        let afterAttack =
            match s3.Attack with
            | Some a0 ->
                let a = { a0 with Elapsed = a0.Elapsed + simDt }
                let w = Attacks.stepWindup a
                let inWindow =
                    a.Elapsed >= w - Config.parryWindowBefore && a.Elapsed <= w + Config.parryWindowAfter
                match pressedLane with
                | Some lane ->
                    if inWindow && lane = Attacks.parryLane a then parrySuccess a s3
                    else 
                        let isEarly = a.Elapsed < w - Config.parryWindowBefore
                        registerMiss a s3 isEarly
                | None ->
                    if a.Elapsed > w + Config.parryWindowAfter then registerMiss a s3 false
                    else { s3 with Attack = Some a }
            | None ->
                match s3.PendingAttack with
                | Some p -> { s3 with Attack = Some p; PendingAttack = None }
                | None ->
                    if s3.Cooldown > 0.0f then
                        let c = s3.Cooldown - simDt
                        if c <= 0.0f then
                            let id = Phases.pickAttack s3.Rng s3.Phase
                            { s3 with Attack = Some(Attacks.make s3.Rng id); Cooldown = -1.0f }
                        else { s3 with Cooldown = c }
                    else s3

        if keyHit KeyboardKey.Space && afterAttack.Mode = Playing && afterAttack.Resonance = Config.resonanceMax then
            triggerCounter afterAttack
        else afterAttack

let private drawSceneWithAmbience (s: GameState) (titanAlpha: float32) (titanYOff: float32) (eyesOverride: float32 option) =
    let lEye, rEye = Render.titanEyeAlphas s.Clock
    let lEye', rEye' =
        match eyesOverride with
        | Some v -> v, v
        | None -> lEye, rEye
    let visor = Render.mechVisorAlpha s.Clock
    // Brief white visor pop right after a parry succeeds (≤120 ms).
    let visorWhite =
        if s.ParryFx < 120.0f then max 0.0f (1.0f - s.ParryFx / 120.0f) else 0.0f
    Render.drawScene s titanYOff titanAlpha lEye' rEye' visor visorWhite

let private attackHintAlpha (s: GameState) =
    if s.Attack.IsSome || s.PendingAttack.IsSome then 0.0f
    elif s.Cooldown <= 0.0f || s.Cooldown > 500.0f then 0.0f
    else
        let p = (500.0f - s.Cooldown) / 500.0f
        let pulse = 0.5 + 0.5 * sin (s.Clock * 6.0) |> float32
        p * (0.4f + 0.6f * pulse)

// Short subtitle under the phase-transition banner, fades in over the first
// 400 ms and out over the last 400 ms of the 1500 ms banner duration.
let private drawBannerSubtitle (s: GameState) =
    if s.MessageTime > 0.0f then
        let total = Config.phaseTransitionMessageDuration
        let elapsed = total - s.MessageTime
        let fadeIn = min 1.0f (elapsed / 400.0f)
        let fadeOut = min 1.0f (s.MessageTime / 400.0f)
        let a = fadeIn * fadeOut
        let line =
            if s.MessageText.StartsWith("PHASE 2") then
                Some "I held your sky for a thousand years. Now feel its weight."
            elif s.MessageText.StartsWith("PHASE 3") then
                Some "Olympus is dust. Your city is next."
            else None
        match line with
        | Some text ->
            Render.centeredText text 140 20 (Raylib.Fade(Color(200uy, 80uy, 70uy, 255uy), a))
        | None -> ()

// "HOLD THE LINE." centered, fades in first 200 ms, fades out last 200 ms of
// the 1000 ms Counter hitstop.
let private drawCounterLine (counterRemaining: float32) =
    if counterRemaining > 0.0f then
        let elapsed = Config.counterDuration - counterRemaining
        let fadeIn = min 1.0f (elapsed / 200.0f)
        let fadeOut = min 1.0f (counterRemaining / 200.0f)
        let a = fadeIn * fadeOut
        Render.centeredText "HOLD THE LINE." 360 28 (Raylib.Fade(Color.White, a))

let private drawEndingLines (lines: string list) (color: Color) (age: float32) =
    // Begin after 500 ms, fade in over 1200 ms.
    if age > 500.0f then
        let a = min 1.0f ((age - 500.0f) / 1200.0f)
        let fade = Raylib.Fade(color, a)
        lines
        |> List.iteri (fun i text ->
            Render.centeredText text (480 + i * 30) 18 fade)

let private victoryLines =
    [ "Atlas kneels."
      "The curse he carried breaks against the city he came to break."
      "Dawn finds the Sentinel still standing." ]

let private defeatLines =
    [ "The Sentinel falls."
      "The sky falls with it."
      "Olympus is dust, and the city is silent." ]

let private warmGold = Color(220uy, 180uy, 110uy, 255uy)
let private dimRed   = Color(180uy, 60uy,  60uy,  255uy)

let private draw (s: GameState) =
    Raylib.BeginDrawing()
    Raylib.ClearBackground(Color.Black)
    let promptAlpha = Render.promptBlinkAlpha s.Clock
    match s.Mode with
    | Intro -> Intro.draw s
    | Playing ->
        drawSceneWithAmbience s 1.0f 0.0f None
        Render.drawAttackHint (attackHintAlpha s)
        Render.drawCounterStreaks s.Effects.CounterTime
        Render.drawRedFlash s.Effects.RedAlpha
        Render.drawHud s
        if not shownFirstAttackHint && s.Attack.IsSome then
            Render.drawFirstAttackHint ()
        drawBannerSubtitle s
        drawCounterLine s.Effects.CounterTime
        Render.drawFlash s.Effects.FlashAlpha
    | Paused ->
        drawSceneWithAmbience s 1.0f 0.0f None
        Render.drawRedFlash s.Effects.RedAlpha
        Render.drawHud s
        Render.drawFlash s.Effects.FlashAlpha
        Render.drawDim Config.pauseOverlayAlpha
        Render.centeredText "PAUSED -- Press P to Resume" 336 48 Color.White
        Render.centeredText "Atlas waits." 392 16 (Raylib.Fade(Color(170uy, 170uy, 170uy, 255uy), 0.85f))
    | Victory ->
        let slumpP = min 1.0f (s.VictoryAge / 1500.0f)
        let yOff = slumpP * 40.0f
        let alphaT = 1.0f - slumpP * 0.5f
        let amber = min 1.0f (s.VictoryAge / 1500.0f)
        let lEye, rEye = Render.titanEyeAlphas s.Clock
        let fading = (lEye + rEye) * 0.5f * (1.0f - slumpP)
        drawSceneWithAmbience s alphaT yOff (Some fading)
        Render.drawAmberWash amber
        Render.drawHud s
        Render.drawFlash s.Effects.FlashAlpha
        Render.centeredText "VICTORY" 300 96 Color.White
        Render.centeredText "Press R to Retry, Q to Quit" 420 28 (Raylib.Fade(Color.White, promptAlpha))
        drawEndingLines victoryLines warmGold s.VictoryAge
    | Defeat ->
        drawSceneWithAmbience s 1.0f 0.0f (Some 1.0f)
        Render.drawHud s
        Render.drawDim Config.defeatOverlayAlpha
        Render.drawDefeatStreaks s.Clock
        Render.centeredText "DEFEAT" 300 96 Color.Red
        Render.centeredText "Press R to Retry, Q to Quit" 420 28 (Raylib.Fade(Color.White, promptAlpha))
        drawEndingLines defeatLines dimRed s.DefeatAge
    Raylib.EndDrawing()

[<EntryPoint>]
let main _ =
    Raylib.InitWindow(Config.windowWidth, Config.windowHeight, "Titan's Curse")
    Raylib.SetTargetFPS(Config.targetFPS)

    let rng = System.Random()
    let mutable s = initialState rng
    let mutable quit = false

    while not quit && not (Raylib.WindowShouldClose()) do
        let dt = Raylib.GetFrameTime() * 1000.0f
        s <- { s with Clock = s.Clock + float (dt / 1000.0f) }
        if keyHit KeyboardKey.Q then quit <- true

        match s.Mode with
        | Intro ->
            let t = s.IntroTime + dt
            if t >= Config.introDuration then
                s <- { s with Mode = Playing; IntroTime = Config.introDuration; Cooldown = Config.firstAttackDelay }
            else
                s <- { s with IntroTime = t }
        | Playing ->
            if keyHit KeyboardKey.P then s <- { s with Mode = Paused }
            else s <- updatePlaying dt s
        | Paused ->
            if keyHit KeyboardKey.P then s <- { s with Mode = Playing }
        | Victory ->
            if keyHit KeyboardKey.R then s <- initialState rng
            else
                s <- { s with
                        Effects = Effects.tick shakeRng s.Effects dt
                        VictoryAge = s.VictoryAge + dt }
        | Defeat ->
            if keyHit KeyboardKey.R then s <- initialState rng
            else s <- { s with DefeatAge = s.DefeatAge + dt }

        draw s

    Raylib.CloseWindow()
    0
