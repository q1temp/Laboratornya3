open System

let rec readSeq () = seq {
    printf "Введите номер дня недели (1-7) или пустая строка для окончания: "
    match Console.ReadLine() with
    | null | "" -> ()
    | s ->
        match Int32.TryParse(s.Trim()) with
        | true, n when n >= 1 && n <= 7 ->
            yield n
            yield! readSeq()
        | _ ->
            printfn "Ошибка: введите целое число от 1 до 7."
            yield! readSeq()
}

let getDayName = function
    | 1 -> "Понедельник"
    | 2 -> "Вторник"
    | 3 -> "Среда"
    | 4 -> "Четверг"
    | 5 -> "Пятница"
    | 6 -> "Суббота"
    | 7 -> "Воскресенье"
    | _ -> "Неверный день"

[<EntryPoint>]
let main argv =
    let numbers = readSeq() |> Seq.toList
    if numbers = [] then
        printfn "Список пуст."
    else
        numbers
        |> Seq.map getDayName
        |> Seq.iter (printfn "%s")
    0
