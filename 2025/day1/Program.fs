open System
open System.IO

// wraps int into range 0-99
let wrapDial x =
    (x % 100 + 100) % 100

let moveDial (instruction: string) (dialPosition: int) : int =
    match instruction with
    | i when i.StartsWith("R") -> // Right
        let clicks = int(instruction.Substring(1))
        let newDialPosition = wrapDial (dialPosition + clicks)
        newDialPosition
    | i when i.StartsWith("L") -> // Left
        let clicks = int(instruction.Substring(1))
        let newDialPosition = wrapDial (dialPosition - clicks)
        newDialPosition
    | _ -> 
        printfn "Invalid Instruction - No direction parsed 'R' or 'L'"
        -99  // we should never reach this

[<EntryPoint>]
let main args =
    let filePath = "instructions.txt"

    let mutable dialPosition = 50
    let mutable zeros = 0

    printfn $"Starting Dial Position: {dialPosition}"

    // open instructions file and loop through each line
    for line in File.ReadLines(filePath) do
        dialPosition <- moveDial line dialPosition

        printfn $"Dial has rotated {line} to point {dialPosition}"

        if dialPosition = 0 then
            zeros <- zeros + 1
            printfn $"Dial has landed on a 0"

    printfn $"Landed on Zero Count: {zeros}"
    0