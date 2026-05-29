module Render

open System.Numerics
open Raylib_cs
open State

let private darkRed = Color(120uy, 20uy, 20uy, 255uy)
let private darkGrey = Color(50uy, 50uy, 50uy, 255uy)
let private darkCyan = Color(0uy, 128uy, 128uy, 255uy)

// Visual-only randomness for camera shake, kept separate from the gameplay RNG
// so that shake sampling does not perturb attack selection.
let private shakeRng = System.Random()

let centeredText (text: string) y size (color: Color) =
    let w = Raylib.MeasureText(text, size)
    Raylib.DrawText(text, (Config.windowWidth - w) / 2, y, size, color)

let drawSky () =
    Raylib.DrawRectangleGradientV(0, 0, Config.windowWidth, Config.windowHeight, darkRed, Color.Black)

// Fixed skyline of varying heights; tops sit in the lower half of the screen.
let private buildings =
    [ 0, 120, 470; 130, 90, 520; 230, 110, 440; 350, 70, 500; 430, 140, 410
      580, 80, 480; 670, 100, 450; 780, 120, 500; 910, 90, 430; 1010, 110, 490
      1130, 150, 460 ]

let drawCity (dx: int) (dy: int) =
    for (x, w, topY) in buildings do
        Raylib.DrawRectangle(x + dx, topY + dy, w, Config.windowHeight - topY, Color.Black)

let private drawMech () =
    Raylib.DrawRectangle(170, 560, 25, 60, Color.Black)
    Raylib.DrawRectangle(235, 560, 25, 60, Color.Black)
    Raylib.DrawRectangle(165, 490, 100, 80, Color.Black)
    Raylib.DrawRectangle(150, 500, 18, 70, Color.Black)
    Raylib.DrawRectangle(262, 500, 18, 70, Color.Black)
    Raylib.DrawRectangle(195, 458, 40, 36, Color.Black)
    // shoulder spike
    Raylib.DrawTriangle(Vector2(150f, 500f), Vector2(168f, 500f), Vector2(159f, 470f), Color.Black)

let private drawTitan (yOff: float32) =
    let y v = float32 v + yOff
    Raylib.DrawCircle(1050, int (y 130), 70f, Color.Black)
    Raylib.DrawTriangle(Vector2(995f, y 95), Vector2(1015f, y 95), Vector2(985f, y 40), Color.Black)
    Raylib.DrawTriangle(Vector2(1085f, y 95), Vector2(1105f, y 95), Vector2(1115f, y 40), Color.Black)
    Raylib.DrawRectangle(970, int (y 200), 160, 240, Color.Black)
    Raylib.DrawRectangle(925, int (y 210), 45, 190, Color.Black)
    Raylib.DrawRectangle(1130, int (y 210), 45, 190, Color.Black)
    Raylib.DrawRectangle(985, int (y 440), 55, 200, Color.Black)
    Raylib.DrawRectangle(1065, int (y 440), 55, 200, Color.Black)

let drawForeground (e: Effects) (titanYOffset: float32) =
    let dx, dy = Effects.shakeOffset shakeRng e 1.0f
    let scale = Effects.counterScale e
    let cam =
        Camera2D(Vector2(float32 (640 + dx), float32 (360 + dy)), Vector2(640f, 360f), 0f, scale)
    Raylib.BeginMode2D(cam)
    drawMech ()
    drawTitan titanYOffset
    Raylib.EndMode2D()

let private laneCenterY lane =
    match lane with
    | High -> Config.telegraphYHigh
    | Mid -> Config.telegraphYMid
    | Low -> Config.telegraphYLow

let drawTelegraph lane =
    let cy = laneCenterY lane
    let x = float32 Config.telegraphX
    let half = float32 Config.telegraphHeight / 2.0f
    let w = float32 Config.telegraphWidth
    Raylib.DrawTriangle(
        Vector2(x, float32 cy - half),
        Vector2(x, float32 cy + half),
        Vector2(x + w, float32 cy),
        Color.Red)

let drawScene (s: GameState) =
    drawSky ()
    let mdx, mdy = Effects.shakeOffset shakeRng s.Effects Config.midgroundShakeFactor
    drawCity mdx mdy
    drawForeground s.Effects 0.0f
    match s.Attack with
    | Some a -> drawTelegraph (Attacks.displayedLane a)
    | None -> ()

let private drawHpBar hp =
    let x, y = Config.hpBarX1, Config.hpBarY1
    let w = Config.hpBarX2 - Config.hpBarX1
    let h = Config.hpBarY2 - Config.hpBarY1
    Raylib.DrawRectangle(x, y, w, h, darkGrey)
    let filled = int (float32 w * float32 (max 0 hp) / 100.0f)
    Raylib.DrawRectangle(x, y, filled, h, Color.Red)
    Raylib.DrawText(sprintf "TITAN HP: %d / 100" (max 0 hp), x, y + h + 4, 20, Color.White)

let private drawResonance res =
    let x, y = Config.resonanceBarX1, Config.resonanceBarY1
    let w = Config.resonanceBarX2 - Config.resonanceBarX1
    let h = Config.resonanceBarY2 - Config.resonanceBarY1
    let gap = 2
    let segW = (w - gap * (Config.resonanceMax - 1)) / Config.resonanceMax
    for i in 0 .. Config.resonanceMax - 1 do
        let c = if i < res then Color.Yellow else darkGrey
        Raylib.DrawRectangle(x + i * (segW + gap), y, segW, h, c)
    Raylib.DrawText("RESONANCE", x + 50, y - 24, 20, Color.White)

let private drawCityBlocks blocks =
    let destroyed = 3 - blocks
    Config.cityBlockPositions
    |> Array.iteri (fun i (bx, by) ->
        Raylib.DrawRectangle(bx, by, Config.cityBlockWidth, Config.cityBlockHeight, Color.Black)
        if i >= blocks then
            let x1, y1 = float32 bx, float32 by
            let x2 = float32 (bx + Config.cityBlockWidth)
            let y2 = float32 (by + Config.cityBlockHeight)
            Raylib.DrawLineEx(Vector2(x1, y1), Vector2(x2, y2), 4f, Color.White)
            Raylib.DrawLineEx(Vector2(x1, y2), Vector2(x2, y1), 4f, Color.White))
    ignore destroyed

let private drawPhase phase =
    Raylib.DrawText(sprintf "PHASE %d" phase, Config.phaseTextX, Config.phaseTextY, Config.phaseTextSize, Color.White)

let private drawMessage (text: string) =
    if text <> "" then
        centeredText text Config.messageLineY Config.messageTextSize Color.White

let drawHud (s: GameState) =
    drawHpBar s.Hp
    drawResonance s.Resonance
    drawCityBlocks s.CityBlocks
    drawPhase s.Phase
    if s.MessageTime > 0.0f then drawMessage s.MessageText

// Static HUD frame for intro phase 3, drawn as dark cyan outlines only.
let drawHudOutline () =
    Raylib.DrawRectangleLines(Config.hpBarX1, Config.hpBarY1, Config.hpBarX2 - Config.hpBarX1, Config.hpBarY2 - Config.hpBarY1, darkCyan)
    Raylib.DrawRectangleLines(Config.resonanceBarX1, Config.resonanceBarY1, Config.resonanceBarX2 - Config.resonanceBarX1, Config.resonanceBarY2 - Config.resonanceBarY1, darkCyan)
    for (bx, by) in Config.cityBlockPositions do
        Raylib.DrawRectangleLines(bx, by, Config.cityBlockWidth, Config.cityBlockHeight, darkCyan)
    Raylib.DrawText("PHASE 1", Config.phaseTextX, Config.phaseTextY, Config.phaseTextSize, darkCyan)

let drawFlash (alpha: float32) =
    if alpha > 0.0f then
        Raylib.DrawRectangle(0, 0, Config.windowWidth, Config.windowHeight, Raylib.Fade(Color.White, alpha))

let drawDim (alpha: float32) =
    Raylib.DrawRectangle(0, 0, Config.windowWidth, Config.windowHeight, Raylib.Fade(Color.Black, alpha))
