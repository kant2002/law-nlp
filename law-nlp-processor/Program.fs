open LawNlp.Parser
open LawNlp.Модель
open FSharp.Data
open Argu
open Parquet.FSharp
open System.IO
open System.Text.RegularExpressions

type HtmlCommandArguments =
    | Url of url: string

    interface IArgParserTemplate with
        member this.Usage =
            match this with
            | Url _ -> "Specify a HTML URL."

type FileCommandArguments =
    | File of path: string

    interface IArgParserTemplate with
        member this.Usage =
            match this with
            | File _ -> "Specify a file path to process."

type TransitionCommandArguments =
    | Source of path: string

    interface IArgParserTemplate with
        member this.Usage =
            match this with
            | Source _ -> "Specify a source path to process. Can be a file or directory."

type CacheCommandArguments =
    | SourceDirectory of path: string
    | Destination of path: string

    interface IArgParserTemplate with
        member this.Usage =
            match this with
            | SourceDirectory _ -> "Specify a source directory."
            | Destination _ -> "Specify a destination Parquet file."

type StatementCommandArguments =
    | Source of path: string
    | Filter of filter: string

    interface IArgParserTemplate with
        member this.Usage =
            match this with
            | Source _ -> "Specify a source path to process. Can be a file or directory."
            | Filter _ -> "Specify a text which should be in the statement."

type Arguments =
    | [<CliPrefix(CliPrefix.None)>] Html of ParseResults<HtmlCommandArguments>
    | [<CliPrefix(CliPrefix.None)>] File of ParseResults<FileCommandArguments>
    | [<CliPrefix(CliPrefix.None)>] Transition of ParseResults<TransitionCommandArguments>
    | [<CliPrefix(CliPrefix.None)>] Cache of ParseResults<CacheCommandArguments>
    | [<CliPrefix(CliPrefix.None)>] Statement of ParseResults<StatementCommandArguments>

    interface IArgParserTemplate with
        member s.Usage =
            match s with
            | Html _ -> "Process HTML data from a URL."
            | File _ -> "Process file"
            | Transition _ -> "Process transition file."
            | Cache _ -> "Create cache file for a source directory"
            | Statement _ -> "Process statement file."

let распечататьПереходы (путьФайла: string) =
    let документ = HtmlDocument.Load путьФайла
    let разобранныйДокумент = разобратьАдилетЗанКз документ
    //printfn "Разобранный документ: %A" разобранныйДокумент
    for line in разобранныйДокумент.Переходы do
        printfn "%s" line

[<EntryPoint>]
let main argv =
    // На Windows по умолчанию используется кодовая страница 437, в которой кириллица превращается в "?"
    System.Console.OutputEncoding <- System.Text.Encoding.UTF8
    let reader = EnvironmentVariableConfigurationReader() :> IConfigurationReader
    let parser = ArgumentParser.Create<Arguments>(programName = "law-nlp-processor")
    let results = parser.Parse(argv, configurationReader = reader)
    let htmlOpt = results.TryGetResult Html
    let fileOpt = results.TryGetResult File
    let transitionOpt = results.TryGetResult Transition
    match results.GetSubCommand() with
    | Html htmlResults ->
        let url = htmlResults.GetResult(HtmlCommandArguments.Url)
        let документ = HtmlDocument.Load url
        let разобранныйДокумент = разобратьАдилетЗанКз документ
        printfn "Разобранный документ: %A" разобранныйДокумент
    | File fileResults ->
        let путьФайла = fileResults.GetResult(FileCommandArguments.File)
        распечататьПереходы путьФайла
    | Transition transitionResults ->
        let путьФайла = transitionResults.GetResult(TransitionCommandArguments.Source)
        let файлы =
            if not (File.Exists путьФайла) then
                System.IO.Directory.GetFiles путьФайла
            else
                [|путьФайла|]
        let обработать переход = 
            try
                let типизированныйПереход = разобратьПереход переход
                match типизированныйПереход with
                | НеспецифицированныйПереход _ ->
                    printfn "%s" переход
                | _ ->
                    ()
            with
            | ex ->
                printfn "%s" переход
        for путьФайла in файлы do
            if путьФайла.EndsWith(".txt") then
                let линии = System.IO.File.ReadAllLines путьФайла
                for line in линии do
                    let переход = line.Split('|')[1]
                    обработать переход
            elif путьФайла.EndsWith(".parquet") then
                use файлДляЧтения = File.OpenRead(путьФайла)
                let документы = ParquetSerializer.Deserialize<ДокументАдилетЗанКз>(файлДляЧтения)
                for документ in документы do
                    for переход in документ.Переходы do
                        обработать переход
    | Cache cacheResults ->
        let директория = cacheResults.GetResult(CacheCommandArguments.SourceDirectory)
        let финальныйПуть = cacheResults.GetResult(CacheCommandArguments.Destination)
        let документы = 
            System.IO.Directory.GetFiles директория
            |> Array.map (fun путьФайла ->
                let документ = HtmlDocument.Load путьФайла
                let разобранныйДокумент = разобратьАдилетЗанКз документ
                let код = Path.GetFileName(путьФайла)
                let язык = Path.GetFileName(Path.GetDirectoryName(путьФайла))
                let источник = $"https://adilet.zan.kz/{язык}/docs/{код}"
                { Источник = источник; Тело = разобранныйДокумент }
            )
        use файлДляЗаписи = File.OpenWrite(финальныйПуть)
        ParquetSerializer.Serialize(документы, файлДляЗаписи)
    | Statement statementResults ->
        let путьФайла = statementResults.GetResult(StatementCommandArguments.Source)
        let файлы =
            if not (File.Exists путьФайла) then
                System.IO.Directory.GetFiles путьФайла
            else
                [|путьФайла|]
        let обработать источник утверждение = 
            try
                let типизированноеУтверждение = разобратьУтверждение утверждение
                match типизированноеУтверждение with
                | НеспецифицированноеУтверждение _ ->
                    printfn "%s|%s\n%s|===================================" источник утверждение источник
                | _ -> ()
            with
            | ex ->
                printfn "%s|%s\n%s|---------------------------" источник утверждение источник
        let фильтр = statementResults.TryGetResult(StatementCommandArguments.Filter)
        let подходящее (утверждение: string) =
            match фильтр with
            | None -> true
            | Some фильтр -> Regex.IsMatch(утверждение, фильтр, RegexOptions.IgnoreCase)
        for путьФайла in файлы do
            if путьФайла.EndsWith(".parquet") then
                use файлДляЧтения = File.OpenRead(путьФайла)
                let документы = ParquetSerializer.Deserialize<ПодзаконныйДокумент>(файлДляЧтения)
                for документ in документы do
                    for утверждение in документ.Тело.Утверджения |> Seq.filter подходящее do
                        обработать документ.Источник утверждение
            else
                let документ = HtmlDocument.Load путьФайла
                let разобранныйДокумент = разобратьАдилетЗанКз документ
                for утверждение in разобранныйДокумент.Утверджения |> Seq.filter подходящее do
                    printfn "%s" утверждение
    0
