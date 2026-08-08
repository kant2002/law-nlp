module LawNlp.Parser
open FSharp.Data
open System

type СтатусДокумента =
    | УтратилСилу
    | Обновленный
    | Новый

type НомерДокумента = string
type Актор = 
| Должность of string
| Учреждение of string
| Страна of string


type ИдентификаторДокумента =
    | Бюллетень of string * string * int (* год *)
    | Закон of Актор * DateOnly * НомерДокумента
    | Кодекс of Актор * DateOnly * НомерДокумента
    | Комментарий of Актор * Актор * DateOnly * НомерДокумента * string option (*комментарий*)
    | Постановление of Актор * DateOnly * НомерДокумента
    | Приказ of Актор list * DateOnly * НомерДокумента
    | Распоряжение of Актор * DateOnly * НомерДокумента
    | Решение of Актор * DateOnly * НомерДокумента
    | СовместныйПриказ of (Актор * DateOnly * НомерДокумента) list
    | Соглашение of DateOnly
    | Указ of Актор * DateOnly * НомерДокумента

type ПереходСтатусаДокумента =
    | СозданниеДокумента of ИдентификаторДокумента
    | РегистрацияДокумента of string * DateOnly * НомерДокумента
    | УтратаСилыДокумента of ИдентификаторДокумента * string option (*комментарий*)
    | НеспецифицированныйПереход of string

type ДокументАдилетЗанКз = {
    Название: string
    Статус: СтатусДокумента
    Переходы: string list
}

let разобратьСтатусДокумента (узел: HtmlNode) =
    match (узел.HasClass("status_yts"), узел.HasClass("status_upd"), узел.HasClass("status_new")) with
    | true, false, false -> УтратилСилу
    | false, true, false -> Обновленный
    | false, false, true -> Новый
    | _ -> failwithf "Неизвестный статус документа: %s (%s)" (узел.InnerText()) (узел.ToString())

let разобратьПереход (текст: string) =
    let парсингТроицы () = 
        let части = текст.Split([|"от"; "года"|], StringSplitOptions.RemoveEmptyEntries)
        let дата = DateOnly.Parse(части[1], System.Globalization.CultureInfo.GetCultureInfoByIetfLanguageTag("ru"))
        let должность = части[0].Replace("Закон ", "").Replace("Постановление ", "").Replace("Приказ ", "").Trim()
        let номерДокумента = части[2].Replace("№", "").Trim()
        (должность, дата, номерДокумента)
    if текст.StartsWith("Приказ") then
        let (должность, дата, номерДокумента) = парсингТроицы()
        СозданниеДокумента (Приказ([Должность должность], дата, номерДокумента))
    elif текст.StartsWith("Постановление") then
        let (должность, дата, номерДокумента) = парсингТроицы()
        СозданниеДокумента (Постановление(Учреждение должность, дата, номерДокумента))
    elif текст.StartsWith("Закон") then
        let (должность, дата, номерДокумента) = парсингТроицы()
        СозданниеДокумента (Закон(Страна должность, дата, номерДокумента))
    else
        НеспецифицированныйПереход текст

let разобратьПереходы (узел: HtmlNode) =
    let очиститьТекст (текст: string) =
        let части = текст.Split([|" Зарегистрирован "|], StringSplitOptions.RemoveEmptyEntries)
        let текст = String.Join(". Зарегистрирован ", части |> Array.map (fun s -> s.Trim()))
        let части = текст.Split([|", зарегистрирован"|], StringSplitOptions.RemoveEmptyEntries)
        let текст = String.Join(". Зарегистрирован", части |> Array.map (fun s -> s.Trim()))
        текст
    let переходы = 
        (очиститьТекст (узел.InnerText())).Split([|'.'|], StringSplitOptions.RemoveEmptyEntries)
        |> Array.map (fun s -> s.Trim())
        |> Array.toList
    переходы |> List.fold (fun (коллектор: string list) переход ->
        if String.IsNullOrWhiteSpace(переход) then коллектор
        else
            let последнийПереход = List.tryLast коллектор
            let склеить (последнийПереход: string) (склейка: string) (переход: string) =
                let новыйПоследний = последнийПереход + склейка + переход
                List.append (List.take (List.length коллектор - 1) коллектор) [новыйПоследний]
            match последнийПереход with
            | Some последнийПереход when 
                                (последнийПереход.Length > 1 
                                    && " 0123456789".LastIndexOf(последнийПереход[последнийПереход.Length - 2]) <> -1 
                                    && "гж".IndexOf(последнийПереход[последнийПереход.Length - 1]) <> -1)
                                || последнийПереход.EndsWith(" см")
                                || последнийПереход.EndsWith(" ст")
                                || последнийПереход.EndsWith(" и.о")
                                || последнийПереход.EndsWith(" И.о")
                                || последнийПереход.EndsWith(" м.а")
                                || ("0123456789".LastIndexOf(последнийПереход[последнийПереход.Length - 1]) <> -1
                                    && "N".LastIndexOf(переход[0]) <> -1)
                                || (последнийПереход.EndsWith(" тіркелді") && переход.StartsWith("Тіркеу "))
                                || переход.StartsWith("~") ->
                склеить последнийПереход ". " переход
            | Some последнийПереход when 
                    (последнийПереход.EndsWith(" и") && переход = "о")
                    || (последнийПереход.EndsWith(" И") && переход = "о")
                    || (последнийПереход.EndsWith(" м") && переход = "а")
                    || ("0123456789".LastIndexOf(последнийПереход[последнийПереход.Length - 1]) <> -1
                        && "0123456789".LastIndexOf(переход[0]) <> -1)->
                склеить последнийПереход "." переход
            | _ -> List.append коллектор [переход]
    ) []
    //|> List.map разобратьПереход

let разобратьАдилетЗанКз (документ: HtmlDocument): ДокументАдилетЗанКз =
    let разборCss (селектор: string) (обработчик: HtmlNode -> 'a) =
        документ.CssSelect(селектор)
        |> List.map обработчик
        |> List.exactlyOne
    let название = разборCss "h1" (fun у -> у.InnerText())
    let статус = разборCss ".status" разобратьСтатусДокумента
    let переходы = разборCss ".container_alpha.slogan p" разобратьПереходы
    let контейнерТекста = разборCss ".container_gamma.text" (fun у -> у.InnerText())
    { Название = название; Статус = статус; Переходы = переходы }

let разобратьHtmlАдилетЗанКз (html: string): ДокументАдилетЗанКз =
    let документ = HtmlDocument.Parse html
    разобратьАдилетЗанКз документ