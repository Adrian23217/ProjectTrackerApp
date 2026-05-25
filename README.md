# Трекер учебных проектов (вариант 14)

Учебное приложение для практики на C#: ООП, слои, JSON, REST API, веб-интерфейс.

## Структура

- `src/ProjectTracker.Core` — модели, репозиторий, сервис
- `src/ProjectTracker.Api` — REST API + веб-страница
- `src/ProjectTracker.ConsoleTest` — тест ООП-модели (скриншот 1)

## Запуск API и сайта

```powershell
cd C:\Users\724\ProjectTrackerApp\src\ProjectTracker.Api
dotnet run --launch-profile http
```

Откройте в браузере:

- Сайт: http://localhost:5178
- Swagger: http://localhost:5178/swagger

## Запуск консольного теста (скриншот 1)

```powershell
cd C:\Users\724\ProjectTrackerApp\src\ProjectTracker.ConsoleTest
dotnet run
```

## Возможности

- просмотр списка учебных проектов;
- добавление, удаление;
- смена статуса;
- сохранение в `Data/projects.json`.

## Стек

- C# / .NET 9
- ASP.NET Core Web API
- System.Text.Json
- HTML + JavaScript (fetch)
