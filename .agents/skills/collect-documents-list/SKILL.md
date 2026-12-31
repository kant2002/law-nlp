---
name: collect-documents-list
description: Собирает список документов по параметрам поиска
license: MIT
compatibility: Requires browsermcp
---

1. Открыть страницу https://adilet.zan.kz/search/advanced в новой вкладке.
2. Выбрать параметры поиск если указаны
3. Нажать кнопку Найти документы
4. Пройтись по каждой странице результатов, на каждой страницу собрать данные с помощью JavaScript
```
[...document.getElementsByTagName("a")].filter((node) => node.attributes["href"].value.startsWith("/rus/docs/") && !node.attributes["href"].value.startsWith("/rus/docs/rss")).map(node => node.attributes["href"].value.replace("/rus/docs/", "")).join("\n")
```
5. Собранные данные на каждой странице записывать в файл