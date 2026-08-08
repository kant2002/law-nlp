module Переход

open Xunit
open LawNlp.Parser
open Настройки

[<Fact>]
let ``Разбор закона`` () =
    let parsedData = разобратьПереход "Закон Республики Казахстан от 27 декабря 2019 года № 290-VІ ЗРК"
    verify parsedData

[<Fact>]
let ``Разбор приказа`` () =
    let parsedData = разобратьПереход "Приказ Министра финансов Республики Казахстан от 15 марта 2013 года № 137"
    verify parsedData

[<Fact>]
let ``Разбор постановления`` () =
    let parsedData = разобратьПереход "Постановление Правительства Республики Казахстан от 1 сентября 2010 года № 870"
    verify parsedData