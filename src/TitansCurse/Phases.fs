module Phases

open State

let cooldownFor phase =
    match phase with
    | 2 -> Config.cooldownP2
    | 3 -> Config.cooldownP3
    | _ -> Config.cooldownP1

let attackPool phase =
    match phase with
    | 2 -> [| A1; A2; A3; A4 |]
    | 3 -> [| A1; A2; A3; A4; A5; A6 |]
    | _ -> [| A1; A2; A3 |]

let pickAttack (rng: System.Random) phase =
    let pool = attackPool phase
    pool.[rng.Next(pool.Length)]
