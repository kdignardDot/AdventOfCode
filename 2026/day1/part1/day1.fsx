open System.IO

let ids = File.ReadAllLines("ids.txt") |> Array.map int32

let mostCommon =
    ids
    |> Array.countBy id
    |> Array.sortByDescending snd
    |> Array.take 3
    |> Array.map fst

let answer = mostCommon.[0] * mostCommon[1] * mostCommon.[2]
printfn $"{answer}"
