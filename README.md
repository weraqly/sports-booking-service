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

## Автентифікація

JWT-токен видається при реєстрації і вході. У Swagger натисніть **Authorize** і вставте токен.

Тестові облікові записи (створюються в режимі Development, див. `appsettings.Development.json`):

| Роль | Email | Пароль |
|---|---|---|
| Адміністратор | admin@sportsbooking.local | Admin12345 |
| Користувач | user@sportsbooking.local | User12345 |

Ключ підпису токенів задається в `Jwt:SigningKey` (`appsettings.json`). Для розгортання замініть його на власний, щонайменше 32 символи.

| Метод | Шлях | Доступ |
|---|---|---|
| POST | /api/auth/register | усі |
| POST | /api/auth/login | усі |
| GET | /api/auth/me | авторизовані |
| GET, PUT | /api/profile | авторизовані |
| PUT | /api/profile/password | авторизовані |
| GET | /api/admin/users | адміністратор |
| PUT | /api/admin/users/{id}/role | адміністратор |

## Тести

```bash
cd backend
dotnet test
```
