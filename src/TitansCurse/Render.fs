module Render

open System
open System.Numerics
open Raylib_cs
open State

let private darkRed     = Color(120uy, 20uy,  20uy,  255uy)
let private darkGrey    = Color(50uy,  50uy,  50uy,  255uy)
let private dimGrey     = Color(120uy, 120uy, 120uy, 255uy)
let private darkCyan    = Color(0uy,   128uy, 128uy, 255uy)
let private cyanVisor   = Color(150uy, 220uy, 255uy, 255uy)
let private eyeRed      = Color(255uy, 65uy,  45uy,  255uy)
let private ribDark     = Color(24uy,  24uy,  24uy,  255uy)
let private lightWindow = Color(220uy, 180uy, 60uy,  255uy)
let private skyTop      = Color(80uy,  10uy,  8uy,   255uy)
let private skyMid      = Color(40uy,  10uy,  6uy,   255uy)
let private horizonGlow = Color(200uy, 60uy,  30uy,  255uy)

// horizon band sits a few pixels above the tallest building (top y = 400)
let private horizonY = 394

// gentle 0.84..1.0 flicker on an ~800 ms cycle
let idleEyeAlpha (t: float) =
    0.92f + 0.08f * float32 (sin (2.0 * Math.PI * t / 0.8))

let centeredText (text: string) y size (color: Color) =
    let w = Raylib.MeasureText(text, size)
    Raylib.DrawText(text, (Config.windowWidth - w) / 2, y, size, color)

let drawSky () =
    Raylib.DrawRectangleGradientV(0, 0, Config.windowWidth, horizonY, skyTop, skyMid)
    Raylib.DrawRectangleGradientV(0, horizonY, Config.windowWidth, Config.windowHeight - horizonY, skyMid, Color.Black)

let drawHorizonGlow (alpha: float32) =
    if alpha > 0.0f then
        let clear = Raylib.Fade(horizonGlow, 0.0f)
        let band  = Raylib.Fade(horizonGlow, alpha * 0.55f)
        Raylib.DrawRectangleGradientV(0, horizonY - 16, Config.windowWidth, 16, clear, band)
        Raylib.DrawRectangle(0, horizonY - 2, Config.windowWidth, 2, Raylib.Fade(horizonGlow, alpha * 0.75f))

// (x, width, topY, antennaHeight, [lit windows: (relX, relY, w, h)])
let private buildings : (int * int * int * int * (int * int * int * int) list) list =
    [ ( -10,  90, 470,  0,  [])
      (  85,  60, 530,  8,  [])
      ( 150, 115, 400, 18,  [(40, 70, 6, 7); (78, 130, 6, 7)])
      ( 270,  72, 510,  0,  [])
      ( 348,  92, 450, 10,  [(30, 100, 5, 6)])
      ( 450,  60, 540,  0,  [])
      ( 515, 130, 405,  0,  [(40, 60, 6, 8); (80, 110, 6, 8)])
      ( 650,  72, 520, 16,  [])
      ( 725,  98, 440,  0,  [(40, 80, 6, 7)])
      ( 828,  72, 500,  6,  [])
      ( 905, 110, 415, 20,  [(40, 100, 6, 7)])
      (1020,  60, 490,  0,  [])
      (1085, 122, 410, 14,  [(50, 90, 7, 7)])
      (1210,  60, 470, 16,  [(20, 110, 5, 6)])
      (1275,  50, 530,  0,  []) ]

let drawCity (dx: int) (dy: int) =
    for (x, w, topY, antH, wins) in buildings do
        Raylib.DrawRectangle(x + dx, topY + dy, w, Config.windowHeight - topY, Color.Black)
        if antH > 0 then
            Raylib.DrawRectangle(x + dx + w / 2 - 1, topY + dy - antH, 3, antH, Color.Black)
        for (rx, ry, ww, hh) in wins do
            Raylib.DrawRectangle(x + dx + rx, topY + dy + ry, ww, hh, lightWindow)

let private drawMech () =
    Raylib.DrawRectangle(170, 598, 30, 82, Color.Black)
    Raylib.DrawRectangle(232, 598, 30, 82, Color.Black)
    Raylib.DrawRectangle(162, 580, 110, 26, Color.Black)
    Raylib.DrawRectangle(157, 520, 122, 70, Color.Black)
    // faint chest-plate split
    Raylib.DrawRectangle(215, 530, 4, 50, ribDark)
    Raylib.DrawTriangle(Vector2(140f, 530f), Vector2(170f, 520f), Vector2(150f, 498f), Color.Black)
    Raylib.DrawTriangle(Vector2(264f, 520f), Vector2(294f, 530f), Vector2(284f, 498f), Color.Black)
    Raylib.DrawRectangle(132, 528, 24, 102, Color.Black)
    Raylib.DrawRectangle(280, 528, 24, 102, Color.Black)
    Raylib.DrawRectangle(126, 624, 32, 24, Color.Black)
    Raylib.DrawRectangle(278, 624, 32, 24, Color.Black)
    Raylib.DrawRectangle(200, 498, 32, 24, Color.Black)
    Raylib.DrawRectangle(190, 470, 52, 32, Color.Black)
    // single horizontal visor slit
    Raylib.DrawRectangle(196, 482, 40, 4, cyanVisor)
    Raylib.DrawRectangle(214, 458, 4, 14, Color.Black)

let private drawTitan (yOff: float32) (titanAlpha: float32) (eyesAlpha: float32) =
    let y v = int (float32 v + yOff)
    let fy v = float32 v + yOff
    let body = Raylib.Fade(Color.Black, titanAlpha)
    let rib  = Raylib.Fade(ribDark, titanAlpha)

    Raylib.DrawRectangle(965, y 470, 60, 250, body)
    Raylib.DrawRectangle(1075, y 470, 60, 250, body)
    Raylib.DrawTriangle(Vector2(945f, fy 720), Vector2(1030f, fy 720), Vector2(965f, fy 692), body)
    Raylib.DrawTriangle(Vector2(1070f, fy 720), Vector2(1155f, fy 720), Vector2(1135f, fy 692), body)

    Raylib.DrawRectangle(900, y 240, 48, 200, body)
    Raylib.DrawRectangle(896, y 430, 56, 140, body)
    Raylib.DrawRectangle(1152, y 240, 48, 200, body)
    Raylib.DrawRectangle(1148, y 430, 56, 140, body)
    Raylib.DrawRectangle(880, y 562, 70, 30, body)
    Raylib.DrawRectangle(1146, y 562, 70, 30, body)

    Raylib.DrawRectangle(940, y 220, 220, 280, body)
    Raylib.DrawCircle(940, y 240, 56f, body)
    Raylib.DrawCircle(1160, y 240, 56f, body)

    // jagged spikes along the upper right shoulder
    for i in 0 .. 4 do
        let bx = float32 (1150 + i * 8)
        let by = fy (220 - i * 6)
        Raylib.DrawTriangle(Vector2(bx, by),
                            Vector2(bx + 14f, by),
                            Vector2(bx + 18f, by - 22f), body)

    // ribbed plating across the torso
    for ry in [ 260; 290; 322; 360; 405 ] do
        Raylib.DrawRectangle(958, y ry, 184, 2, rib)

    Raylib.DrawTriangle(Vector2(990f, fy 200), Vector2(1110f, fy 200), Vector2(1050f, fy 232), body)
    Raylib.DrawRectangle(1015, y 190, 70, 30, body)
    Raylib.DrawRectangle(990, y 108, 120, 84, body)
    Raylib.DrawTriangle(Vector2(990f, fy 108), Vector2(1012f, fy 108), Vector2(978f, fy 36), body)
    Raylib.DrawTriangle(Vector2(1088f, fy 108), Vector2(1110f, fy 108), Vector2(1122f, fy 36), body)

    // recessed eye sockets so the lit dots read as set into the head
    Raylib.DrawRectangle(1005, y 138, 22, 12, rib)
    Raylib.DrawRectangle(1073, y 138, 22, 12, rib)
    if eyesAlpha > 0.0f then
        let eye = Raylib.Fade(eyeRed, eyesAlpha * titanAlpha)
        Raylib.DrawRectangle(1009, y 141, 14, 6, eye)
        Raylib.DrawRectangle(1077, y 141, 14, 6, eye)

let drawForeground (e: Effects) (titanYOff: float32) (eyesAlpha: float32) (titanAlpha: float32) =
    let scale = Effects.counterScale e
    let cam = Camera2D(Vector2(640f + e.ShakeFx, 360f + e.ShakeFy),
                       Vector2(640f, 360f), 0f, scale)
    Raylib.BeginMode2D(cam)
    drawMech ()
    drawTitan titanYOff titanAlpha eyesAlpha
    Raylib.EndMode2D()

let private laneCenterY lane =
    match lane with
    | High -> Config.telegraphYHigh
    | Mid  -> Config.telegraphYMid
    | Low  -> Config.telegraphYLow

let drawLaneGuides (alpha: float32) =
    if alpha > 0.0f then
        let c = Raylib.Fade(darkRed, alpha * 0.35f)
        for ly in [ 80; 280; 480; 640 ] do
            Raylib.DrawRectangle(0, ly, Config.windowWidth, 1, c)

let drawLaneLabels (alpha: float32) (highHighlight: float32) =
    if alpha > 0.0f then
        let dim = Raylib.Fade(dimGrey, alpha * 0.55f)
        let h = max 0.0f (min 1.0f highHighlight)
        let hi = Raylib.Fade(Color(190uy, 210uy, 220uy, 255uy), alpha * (0.55f + 0.4f * h))
        Raylib.DrawText("HIGH", 10, Config.telegraphYHigh - 8, 16, hi)
        Raylib.DrawText("MID",  10, Config.telegraphYMid  - 8, 16, dim)
        Raylib.DrawText("LOW",  10, Config.telegraphYLow  - 8, 16, dim)

let private drawTriangleAt cy alpha (col: Color) =
    let x = float32 Config.telegraphX
    let w = float32 Config.telegraphWidth
    let half = float32 Config.telegraphHeight / 2.0f
    Raylib.DrawTriangle(Vector2(x, float32 cy - half),
                        Vector2(x, float32 cy + half),
                        Vector2(x + w, float32 cy), Raylib.Fade(col, alpha))

let drawTelegraphStatic lane (alpha: float32) =
    drawTriangleAt (laneCenterY lane) alpha (Color(220uy, 40uy, 40uy, 255uy))

let drawTelegraph (a: ActiveAttack) =
    let lane = Attacks.displayedLane a
    let cy = laneCenterY lane
    let stepW = Attacks.stepWindup a
    let windowOpens = stepW - Config.parryWindowBefore
    let inWindow = a.Elapsed >= windowOpens

    if inWindow then
        drawTriangleAt cy 1.0f (Color(255uy, 50uy, 50uy, 255uy))
        let sinceOpen = a.Elapsed - windowOpens
        if sinceOpen >= 0.0f && sinceOpen < 120.0f then
            let p = sinceOpen / 120.0f
            let r = 30.0f + p * 56.0f
            let alpha = 1.0f - p
            let cx = Config.telegraphX + Config.telegraphWidth / 2
            Raylib.DrawCircleLines(cx, cy, r, Raylib.Fade(Color(255uy, 80uy, 70uy, 255uy), alpha))
    else
        // slow 0.5..0.9 pulse on a ~400 ms cycle while winding up
        let t = float a.Elapsed * 0.001
        let p = (sin (2.0 * Math.PI * t / 0.4) + 1.0) * 0.5 |> float32
        let alpha = 0.5f + 0.4f * p
        drawTriangleAt cy alpha (Color(205uy, 30uy, 30uy, 255uy))

    match a.Id with
    | A6 ->
        // brief white flash when the feint switches lanes at 600 ms
        let switch = Config.windupA6Phase1
        if a.Elapsed >= switch && a.Elapsed < switch + 80.0f then
            let p = (a.Elapsed - switch) / 80.0f
            drawTriangleAt cy (1.0f - p) Color.White
    | _ -> ()

let drawScene (s: GameState) (titanYOff: float32) (eyesAlpha: float32) (titanAlpha: float32) =
    drawSky ()
    drawHorizonGlow 1.0f
    let e = s.Effects
    drawCity (int (round e.ShakeMx)) (int (round e.ShakeMy))
    drawForeground e titanYOff eyesAlpha titanAlpha
    match s.Attack with
    | Some a -> drawTelegraph a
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
    Config.cityBlockPositions
    |> Array.iteri (fun i (bx, by) ->
        Raylib.DrawRectangle(bx, by, Config.cityBlockWidth, Config.cityBlockHeight, Color.Black)
        if i >= blocks then
            let x1, y1 = float32 bx, float32 by
            let x2 = float32 (bx + Config.cityBlockWidth)
            let y2 = float32 (by + Config.cityBlockHeight)
            Raylib.DrawLineEx(Vector2(x1, y1), Vector2(x2, y2), 4f, Color.White)
            Raylib.DrawLineEx(Vector2(x1, y2), Vector2(x2, y1), 4f, Color.White))

let private drawPhase phase =
    Raylib.DrawText(sprintf "PHASE %d" phase, Config.phaseTextX, Config.phaseTextY, Config.phaseTextSize, Color.White)

let private drawMessage (text: string) =
    if text <> "" then centeredText text Config.messageLineY Config.messageTextSize Color.White

// Returns true if the message is a phase-transition banner.
let private isBanner (text: string) =
    text.StartsWith("PHASE 2") || text.StartsWith("PHASE 3")

let private drawBannerSweep (remaining: float32) =
    let total = Config.phaseTransitionMessageDuration
    let elapsed = total - remaining
    let sweepDur = 250.0f
    let centerY = Config.messageLineY + Config.messageTextSize / 2
    let bandH = Config.messageTextSize + 20
    let bandY = centerY - bandH / 2
    let fullW = Config.windowWidth
    let red = Raylib.Fade(Color(180uy, 40uy, 30uy, 255uy), 0.55f)
    if elapsed < sweepDur then
        let p = elapsed / sweepDur
        Raylib.DrawRectangle(0, bandY, int (float32 fullW * p), bandH, red)
    elif remaining < sweepDur then
        let p = remaining / sweepDur
        let w = int (float32 fullW * p)
        Raylib.DrawRectangle(fullW - w, bandY, w, bandH, red)
    else
        Raylib.DrawRectangle(0, bandY, fullW, bandH, red)

let drawHud (s: GameState) =
    drawLaneGuides 1.0f
    drawLaneLabels 1.0f 0.0f
    drawHpBar s.Hp
    drawResonance s.Resonance
    drawCityBlocks s.CityBlocks
    drawPhase s.Phase
    if s.MessageTime > 0.0f then
        if isBanner s.MessageText then drawBannerSweep s.MessageTime
        drawMessage s.MessageText

let drawHudOutline () =
    Raylib.DrawRectangleLines(Config.hpBarX1, Config.hpBarY1,
                               Config.hpBarX2 - Config.hpBarX1,
                               Config.hpBarY2 - Config.hpBarY1, darkCyan)
    Raylib.DrawRectangleLines(Config.resonanceBarX1, Config.resonanceBarY1,
                               Config.resonanceBarX2 - Config.resonanceBarX1,
                               Config.resonanceBarY2 - Config.resonanceBarY1, darkCyan)
    for (bx, by) in Config.cityBlockPositions do
        Raylib.DrawRectangleLines(bx, by, Config.cityBlockWidth, Config.cityBlockHeight, darkCyan)
    Raylib.DrawText("PHASE 1", Config.phaseTextX, Config.phaseTextY, Config.phaseTextSize, darkCyan)

let drawFlash (alpha: float32) =
    if alpha > 0.0f then
        Raylib.DrawRectangle(0, 0, Config.windowWidth, Config.windowHeight, Raylib.Fade(Color.White, alpha))

let drawRedFlash (alpha: float32) =
    if alpha > 0.0f then
        Raylib.DrawRectangle(0, 0, Config.windowWidth, Config.windowHeight, Raylib.Fade(Color(200uy, 30uy, 30uy, 255uy), alpha))

// 12 sparse short red streaks radiating from screen center while a Counter is running.
let drawCounterStreaks (counterRemaining: float32) =
    if counterRemaining <= 0.0f then ()
    else
        let elapsed = Config.counterDuration - counterRemaining
        let pNorm = elapsed / Config.counterDuration
        let cx, cy = 640f, 360f
        let baseR = 120f + 360f * pNorm
        let alpha = (1.0f - abs (pNorm - 0.5f) * 2.0f) * 0.7f
        if alpha > 0.0f then
            let col = Raylib.Fade(Color(255uy, 80uy, 60uy, 255uy), alpha)
            for i in 0 .. 11 do
                let theta = float i * Math.PI * 2.0 / 12.0
                let dx = float32 (cos theta)
                let dy = float32 (sin theta)
                let r1 = baseR
                let r2 = baseR + 60f
                Raylib.DrawLineEx(Vector2(cx + dx * r1, cy + dy * r1),
                                  Vector2(cx + dx * r2, cy + dy * r2),
                                  3f, col)

let drawAmberWash (alpha: float32) =
    if alpha > 0.0f then
        Raylib.DrawRectangle(0, 0, Config.windowWidth, Config.windowHeight,
                             Raylib.Fade(Color(255uy, 180uy, 90uy, 255uy), alpha * 0.35f))

// A short hint dot near the Titan's hand, used when the next attack is close.
let drawAttackHint (alpha: float32) =
    if alpha > 0.0f then
        let col = Raylib.Fade(Color(220uy, 60uy, 40uy, 255uy), alpha)
        Raylib.DrawRectangle(914, 588, 6, 6, col)

let drawDefeatStreaks (t: float) =
    // a few diagonal red streaks sliding down the mech, slow
    let col = Raylib.Fade(Color(180uy, 30uy, 30uy, 255uy), 0.6f)
    for i in 0 .. 3 do
        let offset = (float i * 0.7 + t * 0.25) % 1.0
        let y = 480.0 + offset * 180.0
        let x = 170.0 + float i * 30.0
        Raylib.DrawTriangle(Vector2(float32 x, float32 y),
                            Vector2(float32 x + 4f, float32 y),
                            Vector2(float32 x + 12f, float32 y + 28f), col)

let drawDim (alpha: float32) =
    Raylib.DrawRectangle(0, 0, Config.windowWidth, Config.windowHeight, Raylib.Fade(Color.Black, alpha))

let drawRedVignette (alpha: float32) =
    if alpha > 0.0f then
        let edge = Raylib.Fade(Color(110uy, 16uy, 16uy, 255uy), alpha)
        let clear = Raylib.Fade(Color(110uy, 16uy, 16uy, 255uy), 0.0f)
        let band = 220
        Raylib.DrawRectangleGradientV(0, 0, Config.windowWidth, band, edge, clear)
        Raylib.DrawRectangleGradientV(0, Config.windowHeight - band, Config.windowWidth, band, clear, edge)
        Raylib.DrawRectangleGradientH(0, 0, band, Config.windowHeight, edge, clear)
        Raylib.DrawRectangleGradientH(Config.windowWidth - band, 0, band, Config.windowHeight, clear, edge)

let drawScanlines (alpha: float32) =
    if alpha > 0.0f then
        let c = Raylib.Fade(Color(120uy, 20uy, 20uy, 255uy), alpha * 0.25f)
        let mutable y = 0
        while y < Config.windowHeight do
            Raylib.DrawRectangle(0, y, Config.windowWidth, 1, c)
            y <- y + 4

let drawWireBox (x: int) (y: int) (w: int) (h: int) (alpha: float32) =
    if alpha > 0.0f then
        Raylib.DrawRectangleLines(x, y, w, h, Raylib.Fade(darkCyan, alpha))

let drawStagedHudOutline (a1: float32) (a2: float32) (a3: float32) (a4: float32) =
    drawWireBox Config.hpBarX1 Config.hpBarY1 (Config.hpBarX2 - Config.hpBarX1) (Config.hpBarY2 - Config.hpBarY1) a1
    drawWireBox Config.resonanceBarX1 Config.resonanceBarY1
                (Config.resonanceBarX2 - Config.resonanceBarX1)
                (Config.resonanceBarY2 - Config.resonanceBarY1) a2
    for (bx, by) in Config.cityBlockPositions do
        drawWireBox bx by Config.cityBlockWidth Config.cityBlockHeight a3
    if a4 > 0.0f then
        Raylib.DrawText("PHASE 1", Config.phaseTextX, Config.phaseTextY, Config.phaseTextSize, Raylib.Fade(darkCyan, a4))
