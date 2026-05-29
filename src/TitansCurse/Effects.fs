module Effects

open State

let triggerShake (e: Effects) amp dur =
    { e with ShakeAmp = amp; ShakeTime = dur }

let triggerFlash (e: Effects) initAlpha dur =
    { e with FlashAlpha = initAlpha; FlashInit = initAlpha; FlashTime = dur; FlashDur = dur }

let triggerHitstop (e: Effects) dur =
    { e with Hitstop = dur }

let triggerCounterZoom (e: Effects) =
    { e with CounterTime = Config.counterDuration }

let hitstopActive (e: Effects) = e.Hitstop > 0.0f

// Cinematic timers advance in real wall-clock time, including during hitstop.
// Only the gameplay simulation freezes under hitstop, and that is handled by the
// caller. dt is in milliseconds.
let tick (e: Effects) dt =
    let shakeTime = max 0.0f (e.ShakeTime - dt)
    let flashTime = max 0.0f (e.FlashTime - dt)
    let flashAlpha =
        if e.FlashDur <= 0.0f then 0.0f
        else e.FlashInit * (flashTime / e.FlashDur)
    { e with
        ShakeTime = shakeTime
        ShakeAmp = (if shakeTime <= 0.0f then 0.0f else e.ShakeAmp)
        FlashTime = flashTime
        FlashAlpha = flashAlpha
        CounterTime = max 0.0f (e.CounterTime - dt)
        Hitstop = max 0.0f (e.Hitstop - dt) }

let shakeOffset (rng: System.Random) (e: Effects) factor =
    if e.ShakeTime <= 0.0f then 0, 0
    else
        let a = e.ShakeAmp * factor
        let dx = (float32 (rng.NextDouble()) * 2.0f - 1.0f) * a
        let dy = (float32 (rng.NextDouble()) * 2.0f - 1.0f) * a
        int (round dx), int (round dy)

let counterScale (e: Effects) =
    if e.CounterTime <= 0.0f then 1.0f
    else
        let elapsed = Config.counterDuration - e.CounterTime
        if elapsed < Config.counterZoomOutTime then
            1.0f - (1.0f - Config.counterZoomScale) * (elapsed / Config.counterZoomOutTime)
        elif elapsed < Config.counterZoomOutTime + Config.counterZoomHoldTime then
            Config.counterZoomScale
        else
            let backIn = elapsed - Config.counterZoomOutTime - Config.counterZoomHoldTime
            Config.counterZoomScale + (1.0f - Config.counterZoomScale) * (backIn / Config.counterZoomOutTime)
