module Effects

open State

let tickShake (e: Effects) dt =
    if e.ShakeTime <= 0.0f then { e with ShakeAmp = 0.0f; ShakeTime = 0.0f }
    else { e with ShakeTime = e.ShakeTime - dt }

let tickFlash (e: Effects) dt =
    if e.FlashTime <= 0.0f then { e with FlashAlpha = 0.0f }
    else
        let t = e.FlashTime - dt
        let frac = max 0.0f (t / e.FlashDur)
        { e with FlashTime = t; FlashAlpha = e.FlashInit * frac }

let triggerShake (e: Effects) amp dur =
    { e with ShakeAmp = amp; ShakeTime = dur }

let triggerFlash (e: Effects) initAlpha dur =
    { e with FlashAlpha = initAlpha; FlashInit = initAlpha; FlashTime = dur; FlashDur = dur }
