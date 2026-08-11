# law-nlp

Set of tools for analyzing text corpus of the law domain.


How to get list of documents for given filter. 

```
[...document.getElementsByTagName("a")].filter((node) => node.attributes["href"].value.startsWith("/rus/docs/") && !node.attributes["href"].value.startsWith("/rus/docs/rss")).map(node => node.attributes["href"].value.replace("/rus/docs/", "")).join("\n")
```

Обработка базы данных
```
.\Process-Folder.ps1 -FilePath "database\src\rus" | Out-File transitions.txt
.\Process-Folder.ps1 -FilePath "database\src\kaz" | Out-File transitions_kk.txt
```