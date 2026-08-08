module Настройки

open System
open System.IO
open VerifyTests
open VerifyXunit
open Argon

Environment.SetEnvironmentVariable("Verify_DisableClipboard", "true")
VerifierSettings.AddExtraSettings(fun settings -> settings.AddFSharpConverters())
VerifierSettings.UseUtf8NoBom()
let settings = new VerifySettings()
settings.UseDirectory("gold")
settings.DisableDiff()

let verify (data: obj) =
    let verifier = Verifier.BuildVerifier(settings, Path.Combine(__SOURCE_DIRECTORY__, __SOURCE_FILE__))
    verifier.Verify(data) |> Async.AwaitTask