open LawNlp.Parser
open LawNlp.Модель
open FSharp.Data
open Argu

type Arguments =
    | Html of url: string
    | File of path: string
    | Transition of path: string

    interface IArgParserTemplate with
        member s.Usage =
            match s with
            | Html _ -> "specify a HTML URL."
            | File _ -> "specify a file path."
            | Transition _ -> "specify a file path."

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
    match htmlOpt, fileOpt, transitionOpt with
    | Some htmlUrl, None, None ->
        let документ = HtmlDocument.Load htmlUrl
        let разобранныйДокумент = разобратьАдилетЗанКз документ
        printfn "Разобранный документ: %A" разобранныйДокумент
    | None, Some filePath, None ->
        распечататьПереходы filePath
    | None, None, Some путьФайла ->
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
    | _, _, _ ->
        printfn "Invalid arguments. Please specify either a HTML URL or a file path."
    0
