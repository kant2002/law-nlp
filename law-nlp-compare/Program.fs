open System
open System.IO
open FSharp.Data
open LawNlp.Parser

let расстояниеЛевенштейна (первый: string) (второй: string) =
    let предыдущая = Array.init (второй.Length + 1) id
    let текущая = Array.zeroCreate<int> (второй.Length + 1)
    for i in 1 .. первый.Length do
        текущая[0] <- i
        for j in 1 .. второй.Length do
            let стоимость = if первый[i - 1] = второй[j - 1] then 0 else 1
            текущая[j] <- min (min (предыдущая[j] + 1) (текущая[j - 1] + 1)) (предыдущая[j - 1] + стоимость)
        Array.blit текущая 0 предыдущая 0 текущая.Length
    предыдущая[второй.Length]

let сравнить (путьФайла: string) =
    let документ = HtmlDocument.Load путьФайла
    let узел = документ.CssSelect ".container_alpha.slogan p" |> List.exactlyOne
    let исходныйТекст = узел.InnerText().TrimEnd('.')
    let переходы = разобратьПереходы узел |> String.concat ". "
    let расстояние = расстояниеЛевенштейна исходныйТекст переходы
    if расстояние > 0 then
        printfn "%s|%d|%s|%s" (Path.GetFileName путьФайла) расстояние исходныйТекст переходы

[<EntryPoint>]
let main argv =
    // На Windows по умолчанию используется кодовая страница 437, в которой кириллица превращается в "?"
    Console.OutputEncoding <- Text.Encoding.UTF8
    match argv with
    | [| папка |] ->
        for путьФайла in (Directory.GetFiles папка |> Array.sort) do
            try
                сравнить путьФайла
            with ex ->
                eprintfn "%s|%s" (Path.GetFileName путьФайла) ex.Message
        0
    | _ ->
        eprintfn "Использование: law-nlp-compare <папка с HTML-файлами>"
        1
