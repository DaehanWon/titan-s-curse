module Phases

let cooldownForPhase phase =
    match phase with
    | 1 -> Config.cooldownP1
    | 2 -> Config.cooldownP2
    | 3 -> Config.cooldownP3
    | _ -> Config.cooldownP1
