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
      FlashAlpha: float32
      FlashInit: float32
      FlashTime: float32
      FlashDur: float32
      Hitstop: float32
      CounterTime: float32 }

let noEffects =
    { ShakeAmp = 0.0f
      ShakeTime = 0.0f
      FlashAlpha = 0.0f
      FlashInit = 0.0f
      FlashTime = 0.0f
      FlashDur = 0.0f
      Hitstop = 0.0f
      CounterTime = 0.0f }

type GameState =
    { Mode: Mode
      Hp: int
      Resonance: int
      CityBlocks: int
      Phase: int
      Attack: ActiveAttack option
      Cooldown: float32
      MessageText: string
      MessageTime: float32
      IntroTime: float32
      Effects: Effects
      PendingTransition: int option
      Rng: System.Random }

let initialState (rng: System.Random) =
    { Mode = Intro
      Hp = 100
      Resonance = 0
      CityBlocks = 3
      Phase = 1
      Attack = None
      Cooldown = -1.0f
      MessageText = ""
      MessageTime = 0.0f
      IntroTime = 0.0f
      Effects = noEffects
      PendingTransition = None
      Rng = rng }
