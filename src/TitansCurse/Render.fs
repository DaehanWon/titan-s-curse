module Render

open System
open System.Numerics
open Raylib_cs
open State

let private darkGrey    = Color(50uy,  50uy,  50uy,  255uy)
let private dimGrey     = Color(120uy, 120uy, 120uy, 255uy)
let private darkCyan    = Color(0uy,   128uy, 128uy, 255uy)
let private eyeRed      = Color(255uy, 65uy,  45uy,  255uy)
let private ribDark     = Color(24uy,  24uy,  24uy,  255uy)
let private lightWindow = Color(220uy, 180uy, 60uy,  255uy)
let private skyTop      = Color(80uy,  10uy,  8uy,   255uy)
let private skyMid      = Color(40uy,  10uy,  6uy,   255uy)
let private horizonGlow = Color(200uy, 60uy,  30uy,  255uy)

// horizon band sits a few pixels above the tallest building (top y = 400)
let private horizonY = 394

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

let private mechRimGrey = Color(40uy, 40uy, 40uy, 255uy)
let private brightVisor = Color(0uy, 220uy, 255uy, 255uy)

// Mech roughly 240 px tall, planted at ground line ~620. Centered around x≈215.
// Head tops out near y=350, well above the tallest nearby building (~y=400).
let private drawMech (visorAlpha: float32) (visorWhiteAlpha: float32) =
    // Legs — stretched to connect the raised torso to the ground
    Raylib.DrawRectangle(172, 510, 28, 114, Color.Black)
    Raylib.DrawRectangle(232, 510, 28, 114, Color.Black)
    Raylib.DrawRectangle(164, 620, 42, 12, Color.Black)
    Raylib.DrawRectangle(226, 620, 42, 12, Color.Black)
    // Hips
    Raylib.DrawRectangle(164, 496, 106, 20, Color.Black)
    // Torso
    Raylib.DrawRectangle(158, 390, 118, 112, Color.Black)
    Raylib.DrawRectangle(215, 400, 4, 90, ribDark)
    // Shoulders
    Raylib.DrawTriangle(Vector2(138f, 400f), Vector2(168f, 390f), Vector2(148f, 365f), Color.Black)
    Raylib.DrawTriangle(Vector2(264f, 390f), Vector2(296f, 400f), Vector2(286f, 365f), Color.Black)
    // Arms
    Raylib.DrawRectangle(130, 398, 26, 110, Color.Black)
    Raylib.DrawRectangle(278, 398, 26, 110, Color.Black)
    Raylib.DrawRectangle(124, 504, 34, 16, Color.Black)
    Raylib.DrawRectangle(276, 504, 34, 16, Color.Black)
    // Neck + head
    Raylib.DrawRectangle(200, 370, 34, 22, Color.Black)
    Raylib.DrawRectangle(188, 340, 58, 32, Color.Black)
    Raylib.DrawRectangle(214, 326, 6, 16, Color.Black)
    // Visor — 60x8, bright cyan, the visual anchor for the player
    if visorAlpha > 0.0f then
        Raylib.DrawRectangle(186, 350, 60, 8, Raylib.Fade(brightVisor, visorAlpha))
    if visorWhiteAlpha > 0.0f then
        Raylib.DrawRectangle(186, 350, 60, 8, Raylib.Fade(Color.White, visorWhiteAlpha))
    // Outline — 2px dark grey along key edges for separation from city behind
    Raylib.DrawRectangle(156, 390, 2, 112, mechRimGrey)
    Raylib.DrawRectangle(274, 390, 2, 112, mechRimGrey)
    Raylib.DrawRectangle(158, 388, 118, 2, mechRimGrey)
    Raylib.DrawRectangle(186, 340, 2, 32, mechRimGrey)
    Raylib.DrawRectangle(244, 340, 2, 32, mechRimGrey)
    Raylib.DrawRectangle(186, 338, 60, 2, mechRimGrey)

// Atlas. Designed so the silhouette fits y∈[80,620] with feet on the ground
// line at y=620 and head topping out near y=80, well clear of the HP bar at
// y=30..60 even under the 24 px transition shake.
let private drawTitan (yOff: float32) (titanAlpha: float32) (leftEyeAlpha: float32) (rightEyeAlpha: float32) =
    let y v = int (float32 v + yOff)
    let fy v = float32 v + yOff
    let body = Raylib.Fade(Color.Black, titanAlpha)
    let rib  = Raylib.Fade(ribDark, titanAlpha)

    // Legs (top y=460 → ground y=620)
    Raylib.DrawRectangle(975, y 460, 50, 160, body)
    Raylib.DrawRectangle(1085, y 460, 50, 160, body)
    // feet
    Raylib.DrawTriangle(Vector2(960f, fy 620), Vector2(1040f, fy 620), Vector2(975f, fy 600), body)
    Raylib.DrawTriangle(Vector2(1080f, fy 620), Vector2(1160f, fy 620), Vector2(1145f, fy 600), body)

    // Torso block (y=270..460)
    Raylib.DrawRectangle(945, y 270, 220, 200, body)
    // ribbed plating
    for ry in [ 295; 325; 355; 390; 430 ] do
        Raylib.DrawRectangle(960, y ry, 190, 2, rib)

    // Arms hanging down from shoulders (y=260..520)
    Raylib.DrawRectangle(900, y 270, 44, 180, body)
    Raylib.DrawRectangle(894, y 440, 56, 90, body)
    Raylib.DrawRectangle(1166, y 270, 44, 180, body)
    Raylib.DrawRectangle(1160, y 440, 56, 90, body)
    // hand pads
    Raylib.DrawRectangle(880, y 520, 80, 24, body)
    Raylib.DrawRectangle(1150, y 520, 80, 24, body)

    // Shoulder masses on top of the torso (y=240..280)
    Raylib.DrawRectangle(900, y 240, 90, 50, body)
    Raylib.DrawRectangle(1120, y 240, 90, 50, body)
    Raylib.DrawTriangle(Vector2(900f, fy 250), Vector2(960f, fy 240), Vector2(900f, fy 285), body)
    Raylib.DrawTriangle(Vector2(1210f, fy 250), Vector2(1150f, fy 240), Vector2(1210f, fy 285), body)

    // Back-spikes along the shoulders, mirrored
    for i in 0 .. 4 do
        let by = fy (240 - i * 5)
        let lx = float32 (980 - i * 6)
        Raylib.DrawTriangle(Vector2(lx, by), Vector2(lx + 12f, by), Vector2(lx + 6f, by - 22f), body)
        let rx = float32 (1120 + i * 6)
        Raylib.DrawTriangle(Vector2(rx, by), Vector2(rx + 12f, by), Vector2(rx + 6f, by - 22f), body)

    // Neck (y=210..240) — narrower than the head
    Raylib.DrawRectangle(1030, y 210, 50, 32, body)

    // Head (y=110..210), centered around x=1055
    Raylib.DrawRectangle(995, y 110, 120, 100, body)
    // jaw taper
    Raylib.DrawTriangle(Vector2(995f, fy 200), Vector2(1115f, fy 200), Vector2(1055f, fy 232), body)
    // horns — apex at y=88 so even under the 24 px transition shake they sit
    // below the HP bar (y=60)
    Raylib.DrawTriangle(Vector2(995f, fy 110), Vector2(1015f, fy 110), Vector2(980f, fy 88), body)
    Raylib.DrawTriangle(Vector2(1095f, fy 110), Vector2(1115f, fy 110), Vector2(1130f, fy 88), body)
    Raylib.DrawTriangle(Vector2(1040f, fy 110), Vector2(1070f, fy 110), Vector2(1055f, fy 96), body)

    // Eye sockets
    Raylib.DrawRectangle(1008, y 142, 22, 10, rib)
    Raylib.DrawRectangle(1080, y 142, 22, 10, rib)
    if leftEyeAlpha > 0.0f then
        Raylib.DrawRectangle(1012, y 144, 14, 6, Raylib.Fade(eyeRed, leftEyeAlpha * titanAlpha))
    if rightEyeAlpha > 0.0f then
        Raylib.DrawRectangle(1084, y 144, 14, 6, Raylib.Fade(eyeRed, rightEyeAlpha * titanAlpha))

// Per-eye alpha so the two eyes flicker out of sync. visorAlpha is the steady
// cyan visor and visorWhite is the post-parry flash on top of it.
let drawForeground (e: Effects) (titanYOff: float32) (titanAlpha: float32)
                   (leftEye: float32) (rightEye: float32)
                   (visorAlpha: float32) (visorWhite: float32) =
    let scale = Effects.counterScale e
    let cam = Camera2D(Vector2(640f + e.ShakeFx, 360f + e.ShakeFy),
                       Vector2(640f, 360f), 0f, scale)
    Raylib.BeginMode2D(cam)
    drawMech visorAlpha visorWhite
    drawTitan titanYOff titanAlpha leftEye rightEye
    Raylib.EndMode2D()

let private laneCenterY lane =
    match lane with
    | High -> Config.telegraphYHigh
    | Mid  -> Config.telegraphYMid
    | Low  -> Config.telegraphYLow

let private laneBounds lane =
    match lane with
    | High -> 80,  280
    | Mid  -> 280, 480
    | Low  -> 480, 640

let private laneTint lane =
    match lane with
    | High -> Color(220uy, 180uy,  90uy, 255uy)  // warm yellow
    | Mid  -> Color(120uy, 200uy, 220uy, 255uy)  // cyan
    | Low  -> Color(220uy,  80uy,  80uy, 255uy)  // crimson

let drawLaneGuides (alpha: float32) =
    if alpha > 0.0f then
        let c = Raylib.Fade(dimGrey, alpha * 0.4f)
        for ly in [ 80; 280; 480; 640 ] do
            Raylib.DrawRectangle(0, ly, Config.windowWidth, 1, c)

// Three faint horizontal bands across the whole width, one per lane. activeLane
// optionally lifts that lane's band brighter, with extra brightness when the
// parry window is open.
let drawLaneBands (baseAlpha: float32) (activeLane: Lane option) (windowOpen: bool) =
    if baseAlpha > 0.0f then
        for lane in [ High; Mid; Low ] do
            let lo, hi = laneBounds lane
            let isActive = activeLane = Some lane
            let a =
                if isActive && windowOpen then baseAlpha * 0.30f
                elif isActive then baseAlpha * 0.18f
                else baseAlpha * 0.04f
            Raylib.DrawRectangle(0, lo, Config.windowWidth, hi - lo,
                                 Raylib.Fade(laneTint lane, a))

let drawMissLaneFlash (lane: Lane) (alpha: float32) =
    if alpha > 0.0f then
        let lo, hi = laneBounds lane
        Raylib.DrawRectangle(0, lo, Config.windowWidth, hi - lo,
                             Raylib.Fade(Color(240uy, 60uy, 50uy, 255uy), alpha * 0.5f))

let private keyForLane lane =
    match lane with High -> "J" | Mid -> "K" | Low -> "L"

let private laneName lane =
    match lane with High -> "HIGH" | Mid -> "MID" | Low -> "LOW"

let drawLaneLabels (alpha: float32) (activeLane: Lane option) (windowOpen: bool) =
    if alpha > 0.0f then
        for lane in [ High; Mid; Low ] do
            let cy = laneCenterY lane
            let isActive = activeLane = Some lane
            let tint = laneTint lane
            if isActive then
                let labelCol =
                    if windowOpen then Color.White
                    else Raylib.Fade(Color.White, alpha * 0.9f)
                Raylib.DrawText(sprintf "[%s]" (keyForLane lane), 14, cy - 8, 18, labelCol)
                Raylib.DrawText(laneName lane, 52, cy - 8, 16, Raylib.Fade(Color.White, alpha * 0.85f))
            else
                let aText = alpha * 0.55f
                let aKey  = alpha * 0.65f
                Raylib.DrawText(sprintf "[%s]" (keyForLane lane), 14, cy - 8, 16, Raylib.Fade(tint, aKey))
                Raylib.DrawText(laneName lane, 52, cy - 8, 16, Raylib.Fade(tint, aText))

// Left-edge chevron pointing right when a lane is active
let drawLaneChevron (lane: Lane) (windowOpen: bool) =
    let cy = float32 (laneCenterY lane)
    let tint = laneTint lane
    let a = if windowOpen then 1.0f else 0.7f
    let col = Raylib.Fade(tint, a)
    Raylib.DrawTriangle(Vector2(8f, cy - 10f), Vector2(8f, cy + 10f), Vector2(22f, cy), col)

let private drawTriangleAt cy alpha (col: Color) =
    let x = float32 Config.telegraphX
    let w = float32 Config.telegraphWidth
    let half = float32 Config.telegraphHeight / 2.0f
    Raylib.DrawTriangle(Vector2(x, float32 cy - half),
                        Vector2(x, float32 cy + half),
                        Vector2(x + w, float32 cy), Raylib.Fade(col, alpha))

let drawTelegraphStatic lane (alpha: float32) =
    drawTriangleAt (laneCenterY lane) alpha Color.Red

let drawTelegraph (a: ActiveAttack) =
    let lane = Attacks.displayedLane a
    let cy = laneCenterY lane
    let stepW = Attacks.stepWindup a
    let windowOpens = stepW - Config.parryWindowBefore
    let inWindow = a.Elapsed >= windowOpens

    if inWindow then
        // parry window open: bright white flash then red
        let sinceOpen = a.Elapsed - windowOpens
        // quick white-to-red flash over first 60ms
        if sinceOpen < 60.0f then
            drawTriangleAt cy 1.0f Color.White
        else
            drawTriangleAt cy 1.0f Color.Red
        // expanding ring cue
        if sinceOpen >= 0.0f && sinceOpen < 120.0f then
            let p = sinceOpen / 120.0f
            let r = 30.0f + p * 56.0f
            let ringAlpha = 1.0f - p
            let cx = Config.telegraphX + Config.telegraphWidth / 2
            Raylib.DrawCircleLines(cx, cy, r, Raylib.Fade(Color.Red, ringAlpha))
        // "NOW!" text next to triangle
        let nowAlpha = min 1.0f ((Config.parryWindowBefore + Config.parryWindowAfter - sinceOpen) / 100.0f)
        if nowAlpha > 0.0f then
            let tx = Config.telegraphX - 56
            Raylib.DrawText("NOW!", tx, cy - 10, 22, Raylib.Fade(Color.White, nowAlpha))
    else
        // windup phase: dim orange triangle + progress bar + WAIT text
        let progress = a.Elapsed / windowOpens
        let t = float a.Elapsed * 0.001
        let p = (sin (2.0 * Math.PI * t / 0.4) + 1.0) * 0.5 |> float32
        let alpha = 0.45f + 0.25f * p
        let windupColor = Color(255uy, 140uy, 40uy, 255uy)
        drawTriangleAt cy alpha windupColor

        // progress bar under the triangle showing time until parry window
        let barX = Config.telegraphX
        let barY = cy + Config.telegraphHeight / 2 + 6
        let barW = Config.telegraphWidth
        let barH = 4
        Raylib.DrawRectangle(barX, barY, barW, barH, Raylib.Fade(darkGrey, 0.6f))
        let fillW = int (float32 barW * progress)
        let fillColor = if progress > 0.75f then Color.Yellow else windupColor
        Raylib.DrawRectangle(barX, barY, fillW, barH, Raylib.Fade(fillColor, 0.8f))

        // "WAIT..." text — pulses faster as window approaches
        let waitAlpha = 0.4f + 0.3f * p
        let tx = Config.telegraphX - 66
        Raylib.DrawText("WAIT...", tx, cy - 8, 16, Raylib.Fade(dimGrey, waitAlpha))

    match a.Id with
    | A6 ->
        let switch = Config.windupA6Phase1
        if a.Elapsed >= switch && a.Elapsed < switch + 80.0f then
            let p = (a.Elapsed - switch) / 80.0f
            drawTriangleAt cy (1.0f - p) Color.White
    | _ -> ()

// Slightly out-of-phase per-eye flicker so they don't blink in lockstep.
let titanEyeAlphas (t: float) =
    let f phase = 0.92f + 0.075f * float32 (sin (2.0 * Math.PI * (t + phase) / 0.8))
    f 0.0, f 0.15

let mechVisorAlpha (t: float) =
    0.85f + 0.15f * float32 (sin (2.0 * Math.PI * t / 1.2))

let drawScene (s: GameState) (titanYOff: float32) (titanAlpha: float32)
              (leftEye: float32) (rightEye: float32)
              (visorAlpha: float32) (visorWhite: float32) =
    drawSky ()
    drawHorizonGlow 1.0f
    let e = s.Effects
    drawCity (int (round e.ShakeMx)) (int (round e.ShakeMy))
    drawForeground e titanYOff titanAlpha leftEye rightEye visorAlpha visorWhite
    let active = s.Attack |> Option.map Attacks.displayedLane
    let windowOpen =
        match s.Attack with
        | Some a -> a.Elapsed >= Attacks.stepWindup a - Config.parryWindowBefore
        | None -> false
    drawLaneBands 1.0f active windowOpen
    drawLaneGuides 1.0f
    match active with
    | Some lane -> drawLaneChevron lane windowOpen
    | None -> ()
    match s.MissLane with
    | Some ml when s.MissLaneTime > 0.0f ->
        drawMissLaneFlash ml (s.MissLaneTime / Config.missShakeDuration)
    | _ -> ()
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
    // Label sits below the bar with a clear gap, font 20 fits the available
    // 30 px between the bar bottom (y=60) and the next visible elements.
    Raylib.DrawText(sprintf "TITAN HP: %d / 100" (max 0 hp), x, y + h + 8, 20, Color.White)

let private drawResonance res (parryFx: float32) =
    let x, y = Config.resonanceBarX1, Config.resonanceBarY1
    let w = Config.resonanceBarX2 - Config.resonanceBarX1
    let h = Config.resonanceBarY2 - Config.resonanceBarY1
    let gap = 2
    let segW = (w - gap * (Config.resonanceMax - 1)) / Config.resonanceMax
    // The most recently filled segment animates from 0 to full width over 150 ms.
    let growP = max 0.0f (min 1.0f (parryFx / Config.parryFlashDuration))
    for i in 0 .. Config.resonanceMax - 1 do
        let sx = x + i * (segW + gap)
        Raylib.DrawRectangle(sx, y, segW, h, darkGrey)
        if i < res then
            let isNewest = i = res - 1 && parryFx < Config.parryFlashDuration
            let fillW =
                if isNewest then max 1 (int (float32 segW * growP))
                else segW
            Raylib.DrawRectangle(sx, y, fillW, h, Color.Yellow)
    Raylib.DrawText("RESONANCE", x + 50, y - 24, 20, Color.White)

let private keyReminderText = "[J] HIGH   [K] MID   [L] LOW   [SPACE] STRIKE when meter is full   [P] pause"

let private drawKeyReminder () =
    let s = keyReminderText
    let size = 14
    let tw = Raylib.MeasureText(s, size)
    // Centered horizontally, just below the city-block icons
    Raylib.DrawText(s, (Config.windowWidth - tw) / 2, 705, size,
                    Raylib.Fade(dimGrey, 0.6f))

let drawFirstAttackHint () =
    let line1 = "WAIT for the triangle to flash white, THEN press the matching key!"
    let line2 = "[J] = HIGH    [K] = MID    [L] = LOW"
    centeredText line1 220 28 (Raylib.Fade(Color.White, 0.95f))
    centeredText line2 260 24 (Raylib.Fade(Color.Yellow, 0.8f))

let private drawCityBlocks blocks =
    Config.cityBlockPositions
    |> Array.iteri (fun i (bx, by) ->
        Raylib.DrawRectangle(bx, by, Config.cityBlockWidth, Config.cityBlockHeight, darkGrey)
        if i >= blocks then
            let x1, y1 = float32 bx, float32 by
            let x2 = float32 (bx + Config.cityBlockWidth)
            let y2 = float32 (by + Config.cityBlockHeight)
            Raylib.DrawLineEx(Vector2(x1, y1), Vector2(x2, y2), 4f, Color.Red)
            Raylib.DrawLineEx(Vector2(x1, y2), Vector2(x2, y1), 4f, Color.Red))

let private drawPhase phase =
    Raylib.DrawText(sprintf "PHASE %d" phase, Config.phaseTextX, Config.phaseTextY, Config.phaseTextSize, Color.White)

let private drawMessage (text: string) =
    if text <> "" then 
        let color = 
            if text = "HIT!" || text = "TOO EARLY!" then Color.Red 
            elif text = "PARRY!" then Color.Yellow 
            else Color.White
        centeredText text Config.messageLineY Config.messageTextSize color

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
    let active = s.Attack |> Option.map Attacks.displayedLane
    let windowOpen =
        match s.Attack with
        | Some a -> a.Elapsed >= Attacks.stepWindup a - Config.parryWindowBefore
        | None -> false
    drawLaneLabels 1.0f active windowOpen
    drawHpBar s.Hp
    drawResonance s.Resonance s.ParryFx
    drawCityBlocks s.CityBlocks
    drawPhase s.Phase
    drawKeyReminder ()
    if s.MessageTime > 0.0f then
        if isBanner s.MessageText then drawBannerSweep s.MessageTime
        drawMessage s.MessageText

let promptBlinkAlpha (t: float) =
    0.8f + 0.2f * float32 (sin (2.0 * Math.PI * t / 1.5))

let drawHudOutline () =
    let fill = Raylib.Fade(darkCyan, 0.15f)
    let hpW = Config.hpBarX2 - Config.hpBarX1
    let hpH = Config.hpBarY2 - Config.hpBarY1
    Raylib.DrawRectangle(Config.hpBarX1, Config.hpBarY1, hpW, hpH, fill)
    Raylib.DrawRectangleLines(Config.hpBarX1, Config.hpBarY1, hpW, hpH, darkCyan)

    let resW = Config.resonanceBarX2 - Config.resonanceBarX1
    let resH = Config.resonanceBarY2 - Config.resonanceBarY1
    Raylib.DrawRectangle(Config.resonanceBarX1, Config.resonanceBarY1, resW, resH, fill)
    Raylib.DrawRectangleLines(Config.resonanceBarX1, Config.resonanceBarY1, resW, resH, darkCyan)

    for (bx, by) in Config.cityBlockPositions do
        Raylib.DrawRectangle(bx, by, Config.cityBlockWidth, Config.cityBlockHeight, fill)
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
    let col = Raylib.Fade(Color(180uy, 30uy, 30uy, 255uy), 0.6f)
    for i in 0 .. 3 do
        let offset = (float i * 0.7 + t * 0.25) % 1.0
        let y = 390.0 + offset * 230.0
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
