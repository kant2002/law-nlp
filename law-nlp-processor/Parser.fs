module LawNlp.Parser
open FSharp.Data
open System
open LawNlp.Модель

let разобратьСтатусДокумента (узел: HtmlNode) =
    match (узел.HasClass("status_yts"), узел.HasClass("status_upd"), узел.HasClass("status_new")) with
    | true, false, false -> УтратилСилу
    | false, true, false -> Обновленный
    | false, false, true -> Новый
    | _ -> failwithf "Неизвестный статус документа: %s (%s)" (узел.InnerText()) (узел.ToString())

let разобратьПереход (текст: string) =
    let ruCulture = System.Globalization.CultureInfo.GetCultureInfoByIetfLanguageTag("ru")
    let парсингТроицы (текст: string) = 
        let части = текст.Split([|"от"; "года"; "г."; "("; ")"|], StringSplitOptions.RemoveEmptyEntries)
        let дата = DateOnly.Parse(части[1].Replace('p', 'р'), ruCulture)
        let актор = 
            части[0]
                .Replace("Закон ", "")
                .Replace("Кодекс ", "")
                .Replace("Постановление ", "")
                .Replace("Приказ ", "")
                .Replace("Распоряжение ", "")
                .Replace("Решение ", "")
                .Replace("Указ ", "", true, ruCulture)
                .Replace("У К А З ", "").Trim()
        let номерДокумента = части[2].Replace("№", "").Replace("за N ", "").Replace("N", "").Trim()
        let комментарий = if части.Length > 3 then Some(части[3].Trim()) else None
        let комментарий2 = if части.Length > 4 then Some(части[4].Trim()) else None
        (актор, дата, номерДокумента, комментарий, комментарий2)
    if текст.StartsWith("Приказ") then
        let (актор, дата, номерДокумента, комментарий, комментарий2) = парсингТроицы текст
        СозданниеДокумента (Приказ([Должность актор], дата, номерДокумента))
    elif текст.StartsWith("Постановление") then
        let (актор, дата, номерДокумента, комментарий, комментарий2) = парсингТроицы текст
        СозданниеДокумента (Постановление(Учреждение актор, дата, номерДокумента))
    elif текст.StartsWith("Закон") then
        let (актор, дата, номерДокумента, комментарий, комментарий2) = парсингТроицы текст
        СозданниеДокумента (Закон(Страна актор, дата, номерДокумента))
    elif текст.StartsWith("Кодекс") then
        let (актор, дата, номерДокумента, комментарий, комментарий2) = парсингТроицы текст
        СозданниеДокумента (Кодекс(Страна актор, дата, номерДокумента))
    elif текст.StartsWith("Комментарий") then
        let части = текст.Replace("Комментарий ", "").Split([|" к постановлению "|], 2, StringSplitOptions.RemoveEmptyEntries)
        let (актор, дата, номерДокумента, комментарий, комментарий2) = парсингТроицы части[1]
        СозданниеДокумента (Комментарий(Учреждение части[0], Страна актор, дата, номерДокумента, комментарий))
    elif текст.StartsWith("Распоряжение") then
        let (актор, дата, номерДокумента, комментарий, комментарий2) = парсингТроицы текст
        СозданниеДокумента (Распоряжение(Должность актор, дата, номерДокумента))
    elif текст.StartsWith("Решение") then
        let (актор, дата, номерДокумента, комментарий, комментарий2) = парсингТроицы текст
        СозданниеДокумента (Решение(Учреждение актор, дата, номерДокумента))
    elif текст.StartsWith("Совместный приказ") then
        let части = текст.Replace("Совместный приказ", "").Split([|" и "|], 2, StringSplitOptions.RemoveEmptyEntries)
        let приказы = 
            части |> Array.map (fun часть ->
                let (актор, дата, номерДокумента, комментарий, комментарий2) = парсингТроицы часть
                (Должность актор, дата, номерДокумента))
                |> Array.toList
        СозданниеДокумента (СовместныйПриказ приказы)
    elif текст.StartsWith("Соглашение") then
        let части = текст.Replace("Соглашение,", "").Split([|"от"; "года"; "г."|], StringSplitOptions.RemoveEmptyEntries)
        let дата = DateOnly.Parse(части[0].Trim(), ruCulture)
        СозданниеДокумента (Соглашение дата)
    elif текст.StartsWith("Указ", true, ruCulture) || текст.StartsWith("У К А З", true, ruCulture) then
        let (актор, дата, номерДокумента, комментарий, комментарий2) = парсингТроицы текст
        СозданниеДокумента (Указ(Должность актор, дата, номерДокумента))
    elif текст.StartsWith("Бюллетень") then
        let части = текст.Replace("Бюллетень", "").Split([|", "; "г. "|], StringSplitOptions.RemoveEmptyEntries)
        let год = int (части[1].Trim())
        let номер = части[2].Trim().Replace("№", "").Replace("N", "").Trim()
        let статья = части[3].Trim()
        Бюллетень(части[0].Trim(), год, номер, статья)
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