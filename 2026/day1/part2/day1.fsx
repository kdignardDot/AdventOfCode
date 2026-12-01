open System.IO

let ids = File.ReadAllLines("ids.txt") |> Array.map int32
let counts = ids |> Array.countBy id

let multiplyFirstThree (sortedCounts: (int32 * int) array) =
    let top = sortedCounts |> Array.take 3 |> Array.map fst
    top.[0] * top.[1] * top.[2]

let part1 = counts |> Array.sortByDescending snd |> multiplyFirstThree
let part2 = counts |> Array.sortBy snd |> multiplyFirstThree

printfn $"Part1: {part1}"
printfn $"Part2: {part2}"
