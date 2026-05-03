<div align="center">

# Library Manager

**Кроссплатформенное консольное приложение для управления личной библиотекой книг**

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge)](https://dotnet.microsoft.com/)
[![License](https://img.shields.io/badge/license-MPL--2.0-blue?style=for-the-badge)](./License.txt)

[Лицензия](./License.txt)

</div>

---

## О проекте

**Library Manager** позволяет вести личный каталог книг прямо из консоли.

Данные сохраняются в JSON-файл, поэтому книги не пропадают после закрытия программы.

## Возможности

- Добавление книг
- Просмотр всего каталога
- Поиск по названию
- Поиск по автору
- Удаление книги по ID
- Сортировка по названию, автору или году
- Сохранение данных между запусками

## Быстрый старт

### Требования

- **.NET SDK 10.0 или выше**

### Windows

```bat
Scripts\bat\buildAll.bat
Scripts\bat\runAll.bat
```

Или сразу собрать и запустить:

```bat
Scripts\bat\AllBuildRun.bat
```

### Linux / macOS

```bash
sh Scripts/sh/buildAll.sh
sh Scripts/sh/runAll.sh
```

Или сразу собрать и запустить:

```bash
sh Scripts/sh/AllBuildRun.sh
```

## Запуск без скриптов

```bash
dotnet restore
dotnet run
```

## Публикация

### Windows x64

```bash
dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true
```

### macOS Apple Silicon

```bash
dotnet publish -c Release -r osx-arm64 --self-contained true /p:PublishSingleFile=true
```

### Ubuntu / Linux x64

```bash
dotnet publish -c Release -r linux-x64 --self-contained true /p:PublishSingleFile=true
```

Готовые исполняемые файлы появятся в папке `bin/Release/net10.0/<RID>/publish/`.

## Данные

Каталог книг хранится в файле:

```text
Data/library.json
```

Папка `Data` и файл `library.json` создаются автоматически.

## Лицензия

Проект распространяется под лицензией **Mozilla Public License Version 2.0**.

Полный текст лицензии находится в файле [License.txt](./License.txt).
