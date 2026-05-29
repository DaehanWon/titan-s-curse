module Program

open Raylib_cs

[<EntryPoint>]
let main _ =
    Raylib.InitWindow(Config.windowWidth, Config.windowHeight, "Titan's Curse")
    Raylib.SetTargetFPS(Config.targetFPS)

    let mutable quit = false
    while not quit do
        if Raylib.WindowShouldClose() || Raylib.IsKeyPressed(KeyboardKey.Q) then
            quit <- true

        Raylib.BeginDrawing()
        Raylib.ClearBackground(Color.Black)
        Raylib.EndDrawing()

    Raylib.CloseWindow()
    0
