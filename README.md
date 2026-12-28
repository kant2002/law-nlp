# law-nlp

Набор инструметнов для анализа корпуса текстов законов и  Set of tools for analyzing text corpus of the law domain.


How to get list of documents for given filter. 

```
[...document.getElementsByTagName("a")].filter((node) => node.attributes["href"].value.startsWith("/rus/docs/") && !node.attributes["href"].value.startsWith("/rus/docs/rss")).map(node => node.attributes["href"].value.replace("/rus/docs/", "")).join("\n")
```

Полученные коды документов можно сохранить в текстовый файл, например `льготы_по_налогам_и_сборам.txt`. После чего можно скачать HTML документы.

```
./download_db.ps1 -FilePath льготы_по_налогам_и_сборам.txt
```

Обработка базы данных
```
./Process-Folder.ps1 -FilePath "database/src/rus" | Out-File transitions.txt
./Process-Folder.ps1 -FilePath "database/src/kaz" | Out-File transitions_kk.txt
```