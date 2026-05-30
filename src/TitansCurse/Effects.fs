module Effects

open State

let triggerShake (e: Effects) amp dur =
    { e with ShakeAmp = amp; ShakeTime = dur }

let triggerFlash (e: Effects) initAlpha dur =
    { e with FlashAlpha = initAlpha; FlashInit = initAlpha; FlashTime = dur; FlashDur = dur }

let triggerRedFlash (e: Effects) initAlpha dur =
    { e with RedAlpha = initAlpha; RedInit = initAlpha; RedTime = dur; RedDur = dur }

let triggerHitstop (e: Effects) dur =
    { e with Hitstop = dur }

let triggerCounterZoom (e: Effects) =
    { e with CounterTime = Config.counterDuration }

let hitstopActive (e: Effects) = e.Hitstop > 0.0f

let private sample (rng: System.Random) amp =
    (float32 (rng.NextDouble()) * 2.0f - 1.0f) * amp

// Cinematic timers advance in real wall-clock time, including during hitstop.
// Only the gameplay simulation freezes under hitstop, and that is handled by the
// caller. The shake offset is re-sampled here too, so it stops moving on the
// frames where the caller does not tick (pause, defeat). dt is in milliseconds.
let tick (rng: System.Random) (e: Effects) dt =
    let shakeTime = max 0.0f (e.ShakeTime - dt)
    let active = shakeTime > 0.0f
    let flashTime = max 0.0f (e.FlashTime - dt)
    let flashAlpha =
        if e.FlashDur <= 0.0f then 0.0f
        else e.FlashInit * (flashTime / e.FlashDur)
    let midAmp = e.ShakeAmp * Config.midgroundShakeFactor
    let redTime = max 0.0f (e.RedTime - dt)
    let redAlpha =
        if e.RedDur <= 0.0f then 0.0f
        else e.RedInit * (redTime / e.RedDur)
    { e with
        ShakeTime = shakeTime
        ShakeAmp = (if active then e.ShakeAmp else 0.0f)
        ShakeFx = (if active then sample rng e.ShakeAmp else 0.0f)
        ShakeFy = (if active then sample rng e.ShakeAmp else 0.0f)
        ShakeMx = (if active then sample rng midAmp else 0.0f)
        ShakeMy = (if active then sample rng midAmp else 0.0f)
        FlashTime = flashTime
        FlashAlpha = flashAlpha
        RedTime = redTime
        RedAlpha = redAlpha
        CounterTime = max 0.0f (e.CounterTime - dt)
        Hitstop = max 0.0f (e.Hitstop - dt) }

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
