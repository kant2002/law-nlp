---
name: check-statements
description: Проверяет что все утверждения в наборе данных можно разобрать
license: MIT
compatibility: Requires dotnet
---

Для того чтобы проверить что все утверждения в наборе данных можно разобрать, надо запустить 

```shell
dotnet run --project law-nlp-processor statement --source database/cache.parquet
```

В случае если в результатах будет строки https://adilet.zan.kz/rus/docs/{failed_doc_id}|=================================== то надо проанализировать файл `database/src/rus/{failed_doc_id}` и добавить новый тест кейс, который будет содержать утверждения из документа.
В случае если файлов с ошибками несколько, выбрать один произвольный документ с меньшим количеством неразобранных утверждений.