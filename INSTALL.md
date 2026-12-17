## Инструкция по запуску, тестированию и сборке (`INSTALL.md`)

### Требования
- **.NET 10.0 SDK** — для запуска проекта и модульных тестов.
- **Visual Studio** с компонентом **«Разработка классических приложений на C++»** — для Native AOT компиляции в нативный `.exe`.

Все команды выполняются в терминале из корневой папки репозитория.

### 0. Быстрый запуск готового `.exe` (без .NET и Visual Studio)
1. Скачайте из раздела **Releases** репозитория файлы `pis_laba_1.exe` и `file.txt`.
2. Положите их **в одну папку** — программа читает `file.txt` из папки рядом с `.exe`.
3. Запустите `pis_laba_1.exe` двойным кликом (или `.\pis_laba_1.exe` в PowerShell).
4. Если Windows показала окно SmartScreen — нажмите **Подробнее → Выполнить в любом случае**.

### 1. Запуск приложения из исходников
```powershell
dotnet run --project pis_laba_1/pis_laba_1/pis_laba_1.csproj
```

### 2. Запуск модульных тестов
```powershell
dotnet test pis_laba_1/pis_laba_1.slnx
```

### 3. Сборка и компиляция в автономный `.exe` (Native AOT)
Обычная сборка решения:
```powershell
dotnet build pis_laba_1/pis_laba_1.slnx -c Release
```

Компиляция одной командой в нативный `.exe` (**Native AOT**) для всех 64-разрядных Windows (работает без установленного `.NET`):
```powershell
dotnet publish pis_laba_1/pis_laba_1/pis_laba_1.csproj -c Release -r win-x64 -p:PublishAot=true
```

Путь к готовому `.exe`:
`pis_laba_1/pis_laba_1/bin/Release/net10.0/win-x64/publish/pis_laba_1.exe`

### 4. Автоматическая генерация документации (DocFX)
Установка генератора (однократно):
```powershell
dotnet tool install -g docfx
```

Сборка документации и запуск локального веб-сервера просмотра:
```powershell
docfx docfx.json --serve
```
