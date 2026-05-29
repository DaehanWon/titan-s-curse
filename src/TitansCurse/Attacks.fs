module Attacks

open State

// Each attack expands to a list of (lane, windup-ms) steps. A6 is one step here;
// its first/second feint lanes are carried on the ActiveAttack and resolved by
// the windup logic, since both lanes share a single 1100 ms windup.
let steps id =
    match id with
    | A1 -> [ High, Config.windupA1 ]
    | A2 -> [ Mid, Config.windupA2 ]
    | A3 -> [ Low, Config.windupA3 ]
    | A4 -> [ High, Config.windupA4; Low, Config.windupA4 ]
    | A5 -> [ High, Config.windupA5; Mid, Config.windupA5; Low, Config.windupA5 ]
    | A6 -> [ Low, Config.windupA6Total ]
