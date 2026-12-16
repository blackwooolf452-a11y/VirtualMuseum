# Виртуальный музей (Virtual Museum)

Веб-приложение для виртуального посещения музеев, разработанное на **ASP.NET Core Blazor (.NET 8)**.

## Функциональность

- **Экспонаты (Exhibits)**: просмотр карточек экспонатов с изображениями, описанием, категорией и координатами.
- **Туры (Tours)**: добавление и удаление экскурсионных туров (название, дата, гид).
- **Отзывы (Feedback)**: отправка и просмотр отзывов посетителей с оценкой (1–5).
- **Навигация**: боковое меню для перехода между разделами.

## Архитектура и классы

- `Models/Exhibit.cs` — модель экспоната (Id, Name, Description, ImageUrl, Category, Latitude, Longitude)
- `Models/Tour.cs` — модель тура (Id, Title, ScheduledDate, GuideName, ExhibitIds, MaxVisitors)
- `Models/Visitor.cs` — модель посетителя/отзыва (Id, FullName, Email, Feedback, Rating, Date)
- `Services/MuseumDataService.cs` — сервис хранения данных (Singleton), содержит списки и методы `AddTour`, `RemoveTour`, `AddVisitor`.
- `Components/Pages/Exhibits.razor` — страница экспонатов
- `Components/Pages/Tours.razor` — страница управления турами (`@rendermode InteractiveServer`)
- `Components/Pages/Feedback.razor` — страница отзывов (`@rendermode InteractiveServer`)
- `Components/Layout/NavMenu.razor` — боковое меню навигации
- `Program.cs` — регистрация сервисов и настройка Blazor

## Технологии

- .NET 8 (ASP.NET Core Blazor Web App)
- Interactive Server Render Mode
- Bootstrap (стилизация)
- C#

## Запуск проекта

```bash
dotnet run
Затем откройте в браузере адрес из консоли (например, http://localhost:5119).
```