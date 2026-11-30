module BirdWatcher

let lastWeek: int[] = [| 0; 2; 5; 3; 7; 8; 4 |]

let yesterday(counts: int[]): int =
    counts.[Array.length counts - 2]

let total(counts: int[]): int =
    Array.sum counts

let dayWithoutBirds(counts: int[]): bool =
    Array.exists (fun elm -> elm = 0) counts

let incrementTodaysCount(counts: int[]): int[] =
    counts
    |> Array.mapi (fun idx elm -> if idx = Array.length counts - 1 then elm + 1 else elm)

let unusualWeek(counts: int[]): bool =
    let evenDaysZero =
        counts
        |> Array.mapi (fun i x -> if (i + 1) % 2 = 0 then x = 0 else true)
        |> Array.forall id

    let evenDaysTen =
        counts
        |> Array.mapi (fun i x -> if (i + 1) % 2 = 0 then x = 10 else true)
        |> Array.forall id

    let oddDaysFive =
        counts
        |> Array.mapi (fun i x -> if (i + 1) % 2 <> 0 then x = 5 else true)
        |> Array.forall id

    evenDaysZero || evenDaysTen || oddDaysFive
