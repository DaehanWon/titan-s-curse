module Program

open Raylib_cs
open State

[<EntryPoint>]
let main _ =
    Raylib.InitWindow(Config.windowWidth, Config.windowHeight, "Titan's Curse")
    Raylib.SetTargetFPS(Config.targetFPS)

    let rng = System.Random()
    let mutable s = initialState rng
    let mutable quit = false

    while not quit && not (Raylib.WindowShouldClose()) do
        let dt = Raylib.GetFrameTime() * 1000.0f
        if Raylib.IsKeyPressed(KeyboardKey.Q) then quit <- true

        match s.Mode with
        | Intro ->
            let t = s.IntroTime + dt
            if t >= Config.introDuration then
                s <- { s with Mode = Playing; IntroTime = Config.introDuration; Cooldown = Config.firstAttackDelay }
            else
                s <- { s with IntroTime = t }
        | _ -> ()

        Raylib.BeginDrawing()
        Raylib.ClearBackground(Color.Black)
        match s.Mode with
        | Intro -> Intro.draw s
        | _ ->
            Render.drawScene s
            Render.drawHud s
            Render.drawFlash s.Effects.FlashAlpha
        Raylib.EndDrawing()

    Raylib.CloseWindow()
    0
