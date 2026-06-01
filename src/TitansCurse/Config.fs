module Config

// Window
let windowWidth = 1280
let windowHeight = 720
let targetFPS = 60

// Lanes — y ranges [lo, hi)
let laneHighY = (80, 280)
let laneMidY = (280, 480)
let laneLowY = (480, 640)

// Telegraph geometry
let telegraphX = 900
let telegraphWidth = 60
let telegraphHeight = 40
let telegraphYHigh = 180
let telegraphYMid = 380
let telegraphYLow = 560

// Parry window offsets (ms)
let parryWindowBefore = 400.0f   // opens this many ms before windup end
let parryWindowAfter  = 300.0f   // closes this many ms after windup end

// Resonance
let resonanceMax = 5

// Counter
let counterDamage = 20
let counterDuration = 1000.0f
let counterZoomOutTime = 250.0f
let counterZoomHoldTime = 500.0f
let counterZoomScale = 0.85f
let counterFlashAlpha = 1.0f
let counterFlashDuration = 250.0f
let counterHitstop = 1000.0f

// Parry effects
let parryFlashAlpha = 0.6f
let parryFlashDuration = 150.0f
let parryHitstop = 80.0f
let parryMessageDuration = 200.0f

// Miss effects
let missShakeAmplitude = 18.0f
let missShakeDuration = 250.0f
let missMessageDuration = 200.0f

// Phase transitions
let phaseTransitionMessageDuration = 1500.0f
let phaseTransitionShakeAmplitude = 24.0f
let phaseTransitionHitstop = 1500.0f

// Attack windups (ms) — see spec table
let windupA1 = 900.0f
let windupA2 = 900.0f
let windupA3 = 900.0f
let windupA4 = 700.0f
let windupA5 = 600.0f
let windupA6Total = 1100.0f
let windupA6Phase1 = 600.0f   // feint shown for first 600 ms
// windupA6Phase2 = 500 ms implied

// Phase HP thresholds
let phase2Threshold = 66
let phase3Threshold = 33

// Phase cooldowns (ms)
let cooldownP1 = 1500.0f
let cooldownP2 = 1200.0f
let cooldownP3 = 1000.0f

// First attack delay after intro ends
let firstAttackDelay = 1500.0f

// HUD geometry
let hpBarX1 = 40
let hpBarY1 = 30
let hpBarX2 = 1240
let hpBarY2 = 60

let resonanceBarX1 = 540
let resonanceBarY1 = 660
let resonanceBarX2 = 740
let resonanceBarY2 = 690

let cityBlockPositions = [| (40, 670); (100, 670); (160, 670) |]
let cityBlockWidth = 40
let cityBlockHeight = 30

let phaseTextX = 1100
let phaseTextY = 670
let phaseTextSize = 24

let messageLineY = 100
let messageTextSize = 32

// Camera shake
let midgroundShakeFactor = 1.0f / 3.0f

// Victory / defeat
let victoryFlashAlpha = 1.0f
let victoryFlashDuration = 800.0f

// Pause overlay
let pauseOverlayAlpha = 0.5f

// Defeat overlay
let defeatOverlayAlpha = 0.7f

// Intro
let introDuration = 12000.0f

// Intro phase timings (ms from window open)
let introPhase1End = 1000.0f
let introPhase2End = 3000.0f
let introPhase3End = 5000.0f
let introPhase4End = 7000.0f
let introPhase5End = 9500.0f
let introPhase6End = 11000.0f
// introPhase7End = 12000 (introDuration)

let titanRiseStartY = 200.0f   // yOffset at t=7.0 s
let titanRiseFinalY = 0.0f     // yOffset at t=9.5 s
