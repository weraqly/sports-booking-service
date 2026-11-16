# SportsBooking

Онлайн-сервіс бронювання спортивних залів та секцій. Курсова робота з дисципліни «Документування програмного забезпечення та шаблони проектування», варіант 1.

## Технології

- Бекенд: .NET 8, ASP.NET Core Web API, EF Core, SQLite
- Фронтенд: React, TypeScript, Vite

## Структура

```
backend/
  SportsBooking.Domain
  SportsBooking.Application
  SportsBooking.Infrastructure
  SportsBooking.Api
  SportsBooking.Tests
frontend/
docs/
```

## Запуск

Потрібно: .NET 8 SDK, Node.js 20+.

Бекенд:

```bash
cd backend
dotnet run --project SportsBooking.Api
```

API: http://localhost:5080, Swagger: http://localhost:5080/swagger

Фронтенд:

```bash
cd frontend
npm install
npm run dev
```

Застосунок: http://localhost:5173

## База даних

SQLite, файл `backend/SportsBooking.Api/sportsbooking.db`. При першому запуску бекенд сам застосовує міграції і заповнює базу демо-даними: види спорту, центри, зали, тренери, секції, розклад на 14 днів і акції. Щоб почати з чистої бази, видаліть файл і запустіть бекенд знову.

Нова міграція:

```bash
cd backend
dotnet tool restore
dotnet ef migrations add <Назва> --project SportsBooking.Infrastructure --startup-project SportsBooking.Api --output-dir Persistence/Migrations
```

## Тести

```bash
cd backend
dotnet test
```
