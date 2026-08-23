module Утверждение

open Xunit
open LawNlp.Parser
open Настройки

[<Fact>]
let ``Разбор сноски`` () =
    let parsedData = разобратьУтверждение "Сноска. Вводится в действие с 01.01.2026 в соответствии с пунктом 2 настоящего решения."
    verify parsedData
