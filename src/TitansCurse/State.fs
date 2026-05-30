module State

type Lane =
    | High
    | Mid
    | Low

type AttackId =
    | A1
    | A2
    | A3
    | A4
    | A5
    | A6

// A scheduled or in-flight attack. Steps holds the lane sequence; for A6 the
// telegraph lane changes mid-windup so the feint lane is tracked separately.
type ActiveAttack =
    { Id: AttackId
      Steps: (Lane * float32) list
      StepIndex: int
      Elapsed: float32
      FeintLane: Lane option }

type Mode =
    | Intro
    | Playing
    | Paused
    | Victory
    | Defeat

type Effects =
    { ShakeAmp: float32
      ShakeTime: float32
      // Foreground and midground shake offsets for the current frame, each
      // re-sampled while the shake runs. Stored here rather than sampled in
      // Render so they freeze when the sim is paused or stopped.
      ShakeFx: float32
      ShakeFy: float32
      ShakeMx: float32
      ShakeMy: float32
      FlashAlpha: float32
      FlashInit: float32
      FlashTime: float32
      FlashDur: float32
      // Brief red overlay used by phase-transition entry. Same linear-decay model
      // as the white flash; kept separate so a parry mid-transition does not
      // overwrite the red transition flash.
      RedAlpha: float32
      RedInit: float32
      RedTime: float32
      RedDur: float32
      Hitstop: float32
      CounterTime: float32 }

let noEffects =
    { ShakeAmp = 0.0f
      ShakeTime = 0.0f
      ShakeFx = 0.0f
      ShakeFy = 0.0f
      ShakeMx = 0.0f
      ShakeMy = 0.0f
      FlashAlpha = 0.0f
      FlashInit = 0.0f
      FlashTime = 0.0f
      FlashDur = 0.0f
      RedAlpha = 0.0f
      RedInit = 0.0f
      RedTime = 0.0f
      RedDur = 0.0f
      Hitstop = 0.0f
      CounterTime = 0.0f }

type GameState =
    { Mode: Mode
      Hp: int
      Resonance: int
      CityBlocks: int
      Phase: int
      Attack: ActiveAttack option
      // Next step of a multi-step attack, waiting to appear once the previous
      // step has resolved (and any hitstop has ended).
      PendingAttack: ActiveAttack option
      Cooldown: float32
      MessageText: string
      MessageTime: float32
      IntroTime: float32
      Effects: Effects
      // Set while a Counter's hitstop is running so the HP/phase check happens
      // on the frame it ends.
      AfterCounter: bool
      // Wall-clock seconds since the run started; drives idle cosmetic motion
      // (Titan eye flicker, horizon glow pulse). Never reset by gameplay events.
      Clock: float
      // ms since entering Victory mode; drives the amber wash and Titan slump.
      VictoryAge: float32
      // ms since entering Defeat mode; drives the closing-line fade-in.
      DefeatAge: float32
      // ms since the most recent successful parry; used to grow the new
      // resonance segment and flash the mech visor white briefly.
      ParryFx: float32
      // Lane the player should have parried on the most recent miss, plus ms
      // remaining on the brighter band flash so the player learns the lane.
      MissLane: Lane option
      MissLaneTime: float32
      Rng: System.Random }

let initialState (rng: System.Random) =
    { Mode = Intro
      Hp = 100
      Resonance = 0
      CityBlocks = 3
      Phase = 1
      Attack = None
      PendingAttack = None
      Cooldown = -1.0f
      MessageText = ""
      MessageTime = 0.0f
      IntroTime = 0.0f
      Effects = noEffects
      AfterCounter = false
      Clock = 0.0
      VictoryAge = 0.0f
      DefeatAge = 0.0f
      ParryFx = 9999.0f
      MissLane = None
      MissLaneTime = 0.0f
      Rng = rng }
