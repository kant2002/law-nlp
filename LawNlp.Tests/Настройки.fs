module Настройки

open System
open System.IO
open VerifyTests
open VerifyXunit
open Argon

type IsoDateConverter() = 
    inherit JsonConverter()
    override _.CanConvert(``type``: Type) =
        ``type`` = typeof<DateOnly>
    override _.ReadJson(reader: JsonReader, ``type``: Type, existingValue: obj, serializer: JsonSerializer) =
        let dateString = reader.Value :?> string
        DateOnly.ParseExact(dateString, "yyyy-MM-dd")
    override _.WriteJson(writer: JsonWriter, value: obj, settings: JsonSerializer) =
        writer.WriteValue(((value :?> DateOnly).ToString("yyyy-MM-dd")))

Environment.SetEnvironmentVariable("Verify_DisableClipboard", "true")
VerifierSettings.AddExtraSettings(fun settings -> 
    settings.Converters.Add(IsoDateConverter())
    settings.AddFSharpConverters()
    )
VerifierSettings.UseUtf8NoBom()
let settings = new VerifySettings()
settings.UseDirectory("gold")
settings.DisableDiff()

let verify (data: obj) =
    let verifier = Verifier.BuildVerifier(settings, Path.Combine(__SOURCE_DIRECTORY__, __SOURCE_FILE__))
    verifier.Verify(data) |> Async.AwaitTask