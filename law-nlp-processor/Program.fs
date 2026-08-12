open LawNlp.Parser
open LawNlp.Модель
open FSharp.Data
open Argu
open Parquet.FSharp
open System.IO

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

type CacheCommandArguments =
    | SourceDirectory of path: string
    | Destination of path: string

    interface IArgParserTemplate with
        member this.Usage =
            match this with
            | SourceDirectory _ -> "Specify a source directory."
            | Destination _ -> "Specify a destination Parquet file."

type Arguments =
    | [<CliPrefix(CliPrefix.None)>] Html of ParseResults<HtmlCommandArguments>
    | [<CliPrefix(CliPrefix.None)>] File of ParseResults<FileCommandArguments>
    | [<CliPrefix(CliPrefix.None)>] Transition of ParseResults<FileCommandArguments>
    | [<CliPrefix(CliPrefix.None)>] Cache of ParseResults<CacheCommandArguments>

    interface IArgParserTemplate with
        member s.Usage =
            match s with
            | Html _ -> "Process HTML data from a URL."
            | File _ -> "Process file"
            | Transition _ -> "Process transition file."
            | Cache _ -> "Create cache file for a source directory"

let распечататьПереходы (путьФайла: string) =
    let документ = HtmlDocument.Load путьФайла
    let разобранныйДокумент = разобратьАдилетЗанКз документ
    //printfn "Разобранный документ: %A" разобранныйДокумент
    for line in разобранныйДокумент.Переходы do
        printfn "%s" line

[<EntryPoint>]
let main argv =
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
        let путьФайла = transitionResults.GetResult(FileCommandArguments.File)
        let линии = System.IO.File.ReadAllLines путьФайла
        for line in линии do
            let переход = line.Split('|')[1]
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
    | Cache cacheResults ->
        let директория = cacheResults.GetResult(CacheCommandArguments.SourceDirectory)
        let финальныйПуть = cacheResults.GetResult(CacheCommandArguments.Destination)
        let документы = 
            System.IO.Directory.GetFiles директория
            |> Array.map (fun путьФайла ->
                let документ = HtmlDocument.Load путьФайла
                let разобранныйДокумент = разобратьАдилетЗанКз документ
                разобранныйДокумент
            )
        use файлДляЗаписи = File.OpenWrite(финальныйПуть)
        ParquetSerializer.Serialize(документы, файлДляЗаписи)
    0
