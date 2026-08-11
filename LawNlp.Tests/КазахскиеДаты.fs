module КазахскиеДаты

open Xunit
open LawNlp.Parser
open System

[<Theory>]
[<InlineDataAttribute("2015 жылғы 30 қаңтардағы", 2015, 1, 30)>]
[<InlineDataAttribute("2026 жылы 22 қаңтарда", 2026, 1, 22)>]
[<InlineDataAttribute("2002 жылғы 15 қаңтар", 2002, 1, 15)>]
[<InlineDataAttribute("2018 жылғы 28 ақпандағы", 2018, 2, 28)>]
[<InlineDataAttribute("2024 жылғы 29 ақпанда", 2024, 2, 29)>]
[<InlineDataAttribute("1999 жылғы 10 ақпан", 1999, 2, 10)>]
[<InlineDataAttribute("2009 жылдың 6 наурызында", 2009, 3, 6)>]
[<InlineDataAttribute("2015 жылғы 12 наурыздағы", 2015, 3, 12)>]
[<InlineDataAttribute("2024 жылғы 19 наурызда", 2024, 3, 19)>]
[<InlineDataAttribute("2015 жылғы 15 сәуірдегі", 2015, 4, 15)>]
[<InlineDataAttribute("2026 жылғы 17 сәуірде", 2026, 4, 17)>]
[<InlineDataAttribute("2001 жылғы 2 сәуір", 2001, 4, 2)>]
[<InlineDataAttribute("1998 жылғы 8 мамырдағы", 1998, 5, 8)>]
[<InlineDataAttribute("2024 жылғы 30 мамырда", 2024, 5, 30)>]
[<InlineDataAttribute("1999 жылғы 11 мамыр", 1999, 5, 11)>]
[<InlineDataAttribute("2013 жылы 14 маусымда", 2013, 6, 14)>]
[<InlineDataAttribute("1999 жылғы 24 маусым", 1999, 6, 24)>]
[<InlineDataAttribute("1999 жылғы 20 шілде", 1999, 7, 20)>]
[<InlineDataAttribute("2022 жылғы 11 шiлдедегi", 2022, 7, 11)>]
[<InlineDataAttribute("2022 жылғы 11 шілдедегі", 2022, 7, 11)>]
[<InlineDataAttribute("2014 жылғы 3 шiлдедегі", 2014, 7, 3)>]
[<InlineDataAttribute("2024 жылғы 1 шілдедегіi", 2024, 7, 1)>]
[<InlineDataAttribute("2018 жылғы 3 шілдеде", 2018, 7, 3)>]
[<InlineDataAttribute("2003 жылғы 6 тамыздағы", 2003, 8, 6)>]
[<InlineDataAttribute("2021 жылғы 2 тамызда", 2021, 8, 2)>]
[<InlineDataAttribute("12 тамыз 1992 ж.", 1992, 8, 12)>]
[<InlineDataAttribute("2007 жылғы 11 қыркүйектегі", 2007, 9, 11)>]
[<InlineDataAttribute("2015 жылы 9 қыркүйекте", 2015, 9, 9)>]
[<InlineDataAttribute("2001 жылғы 11 қыркүйек", 2001, 9, 11)>]
[<InlineDataAttribute("2000 жылғы 21 қазанда", 2000, 10, 21)>]
[<InlineDataAttribute("2000 жылғы 21 қазан", 2000, 10, 21)>]
[<InlineDataAttribute("2025 жылғы 28 қарашадағы", 2025, 11, 28)>]
[<InlineDataAttribute("2025 жылғы 27 қарашада", 2025, 11, 27)>]
[<InlineDataAttribute("1998 жылғы 9 қараша", 1998, 11, 9)>]
[<InlineDataAttribute("2013 жылы 13 желтоқсанда", 2013, 12, 13)>]
[<InlineDataAttribute("2020 жылғы 10 желтоқсандағы", 2020, 12, 10)>]
[<InlineDataAttribute("2025 жылғы 23 желтоқсанда", 2025, 12, 23)>]
let ``Разбор`` (текст, ожидаемыйГод, ожидаемыйМесяц, ожидаемыйДень) =
    let данные = разобратьсяКазахскуюДату текст (System.Globalization.CultureInfo.GetCultureInfoByIetfLanguageTag("kk"))
    Assert.Equal(DateOnly(ожидаемыйГод, ожидаемыйМесяц, ожидаемыйДень), данные)