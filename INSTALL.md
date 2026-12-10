\# Инструкция по установке, запуску и сборке (`INSTALL.md`)



\## Требования к окружению

\- \*\*.NET 10.0 SDK\*\* (для запуска из исходного кода и выполнения тестов).

\- \*\*Visual Studio\*\* с установленным компонентом \*\*«Разработка классических приложений на C++»\*\* (\*Desktop development with C++\*) — требуется для компиляции в нативный `.exe` через \*\*Native AOT\*\*.



Все команды ниже выполняются в терминале (PowerShell / CMD) из корневой папки репозитория.



\## 1. Запуск приложения

```powershell

dotnet run --project pis\_laba\_1/pis\_laba\_1/pis\_laba\_1.csproj

```



\## 2. Запуск модульных тестов (xUnit)

```powershell

dotnet test pis\_laba\_1/pis\_laba\_1.slnx

```



\## 3. Сборка проекта и компиляция в автономный `.exe` (Native AOT)



Обычная Release-сборка решения:

```powershell

dotnet build pis\_laba\_1/pis\_laba\_1.slnx -c Release

```



Компиляция одной командой в нативный исполняемый файл `.exe` (\*\*Ahead-of-Time / Native AOT\*\*) для 64-разрядных систем Windows (запускается нативно на любой Windows x64 \*\*без установленного .NET\*\*):

```powershell

dotnet publish pis\_laba\_1/pis\_laba\_1/pis\_laba\_1.csproj -c Release -r win-x64 -p:PublishAot=true

```



Готовый скомпилированный `.exe` и входной файл `file.txt` будут находиться по пути:

```text

pis\_laba\_1/pis\_laba\_1/bin/Release/net10.0/win-x64/publish/pis\_laba\_1.exe

```

