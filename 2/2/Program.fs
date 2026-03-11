open System

let rec readNumbers () = seq {
    printf "Введите число (или 'стоп' для завершения): "
    let input = Console.ReadLine()

    if input = null || input.Trim().ToLower() = "стоп" then
        ()  
    else
        match Int32.TryParse(input.Trim()) with
        | true, num ->
            yield num
            yield! readNumbers() 
        | false, _ ->
            printfn "Ошибка: нужно ввести целое число"
            yield! readNumbers() 
}

let countByDigitLength numbers k =
    numbers
    |> Seq.fold (fun count n ->
        let len = if n = 0 then 1 else string (abs n) |> String.length
        if len = k then count + 1 else count
    ) 0

[<EntryPoint>]
let main argv =
    printfn "подсчёт чисел по количеству цифр\n"

    let numbers = readNumbers()  
    let numbersList = numbers |> Seq.cache |> Seq.toList  

    if numbersList = [] then
        printfn "Вы не ввели ни одного числа."
    else
        printfn "Введены числа: %A" numbersList

        printf "\nВведите k (сколько цифр должно быть в числе): "
        let kInput = Console.ReadLine()

        match Int32.TryParse(kInput) with
        | true, k when k > 0 ->
            let result = countByDigitLength numbersList k
            printfn "Чисел с %d цифрами: %d" k result
        | _ ->
            printfn "Ошибка: нужно ввести положительное целое число"

    0