module Program

open Raylib_cs
open State

// Raylib's IsKeyPressed returns CBool; F# won't implicitly use it as an if-condition.
let keyHit (k: KeyboardKey) : bool = Raylib.IsKeyPressed k

// Separate from the gameplay RNG so camera-shake sampling never shifts attack picks.
let private shakeRng = System.Random()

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
        Effects = eff }
    |> resolveStep a

let private registerMiss (a: ActiveAttack) (s: GameState) =
    let blocks = s.CityBlocks - 1
    let resolved =
        { s with
            CityBlocks = blocks
            MessageText = "HIT!"
            MessageTime = Config.missMessageDuration
            Effects = Effects.triggerShake s.Effects Config.missShakeAmplitude Config.missShakeDuration }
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
        if s1.MessageTime > 0.0f then
            let mt = s1.MessageTime - dt
            { s1 with MessageTime = max 0.0f mt; MessageText = (if mt <= 0.0f then "" else s1.MessageText) }
        else s1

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
                    else registerMiss a s3
                | None ->
                    if a.Elapsed > w + Config.parryWindowAfter then registerMiss a s3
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
    let eyes = defaultArg eyesOverride (Render.idleEyeAlpha s.Clock)
    Render.drawScene s titanYOff eyes titanAlpha

// Soft pulsing dot at the Titan's hand when an attack is imminent — appears
// once the cooldown is below ~500 ms and no telegraph is active.
let private attackHintAlpha (s: GameState) =
    if s.Attack.IsSome || s.PendingAttack.IsSome then 0.0f
    elif s.Cooldown <= 0.0f || s.Cooldown > 500.0f then 0.0f
    else
        let p = (500.0f - s.Cooldown) / 500.0f
        let pulse = 0.5 + 0.5 * sin (s.Clock * 6.0) |> float32
        p * (0.4f + 0.6f * pulse)

let private draw (s: GameState) =
    Raylib.BeginDrawing()
    Raylib.ClearBackground(Color.Black)
    match s.Mode with
    | Intro -> Intro.draw s
    | Playing ->
        drawSceneWithAmbience s 1.0f 0.0f None
        Render.drawAttackHint (attackHintAlpha s)
        Render.drawCounterStreaks s.Effects.CounterTime
        Render.drawRedFlash s.Effects.RedAlpha
        Render.drawHud s
        Render.drawFlash s.Effects.FlashAlpha
    | Paused ->
        drawSceneWithAmbience s 1.0f 0.0f None
        Render.drawRedFlash s.Effects.RedAlpha
        Render.drawHud s
        Render.drawFlash s.Effects.FlashAlpha
        Render.drawDim Config.pauseOverlayAlpha
        Render.centeredText "PAUSED -- Press P to Resume" 336 48 Color.White
    | Victory ->
        let slumpP = min 1.0f (s.VictoryAge / 1500.0f)
        let yOff = slumpP * 40.0f
        let alphaT = 1.0f - slumpP * 0.5f
        let amber = min 1.0f (s.VictoryAge / 1500.0f)
        drawSceneWithAmbience s alphaT yOff (Some (Render.idleEyeAlpha s.Clock * (1.0f - slumpP)))
        Render.drawAmberWash amber
        Render.drawHud s
        Render.drawFlash s.Effects.FlashAlpha
        Render.centeredText "VICTORY" 300 96 Color.White
        Render.centeredText "Press R to Retry, Q to Quit" 420 28 Color.White
    | Defeat ->
        drawSceneWithAmbience s 1.0f 0.0f (Some 1.0f)
        Render.drawHud s
        Render.drawDim Config.defeatOverlayAlpha
        Render.drawDefeatStreaks s.Clock
        Render.centeredText "DEFEAT" 300 96 Color.Red
        Render.centeredText "Press R to Retry, Q to Quit" 420 28 Color.White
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

        draw s

    Raylib.CloseWindow()
    0
