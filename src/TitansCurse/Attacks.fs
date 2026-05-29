module Attacks

open State

let private stepsFor id =
    match id with
    | A1 -> [ High, Config.windupA1 ]
    | A2 -> [ Mid, Config.windupA2 ]
    | A3 -> [ Low, Config.windupA3 ]
    | A4 -> [ High, Config.windupA4; Low, Config.windupA4 ]
    | A5 -> [ High, Config.windupA5; Mid, Config.windupA5; Low, Config.windupA5 ]
    | A6 -> [ Low, Config.windupA6Total ]   // lane is overwritten by the feint pick below

let private randomLane (rng: System.Random) =
    match rng.Next(3) with
    | 0 -> High
    | 1 -> Mid
    | _ -> Low

// Builds the attack instance, resolving A6's random X (shown first) and Y (the
// real lane). For A6 the single step carries lane Y so the parry checks Y, and X
// is kept in FeintLane for the first 600 ms of the windup.
let make (rng: System.Random) id =
    match id with
    | A6 ->
        let x = randomLane rng
        let mutable y = randomLane rng
        while y = x do
            y <- randomLane rng
        { Id = A6
          Steps = [ y, Config.windupA6Total ]
          StepIndex = 0
          Elapsed = 0.0f
          FeintLane = Some x }
    | _ ->
        { Id = id
          Steps = stepsFor id
          StepIndex = 0
          Elapsed = 0.0f
          FeintLane = None }

let currentStep (a: ActiveAttack) = List.item a.StepIndex a.Steps

// The lane the player must parry for the current step.
let parryLane (a: ActiveAttack) = fst (currentStep a)

let stepWindup (a: ActiveAttack) = snd (currentStep a)

// The lane currently drawn on screen. A6 shows the feint lane X for the first
// 600 ms, then switches to Y.
let displayedLane (a: ActiveAttack) =
    match a.Id, a.FeintLane with
    | A6, Some x when a.Elapsed < Config.windupA6Phase1 -> x
    | _ -> parryLane a

let isLastStep (a: ActiveAttack) = a.StepIndex = List.length a.Steps - 1
