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

## Каталог

Публічні ендпоінти (без авторизації):

| Метод | Шлях | Фільтри |
|---|---|---|
| GET | /api/catalog/filters | значення для фільтрів: види спорту, міста, рівні, вікові категорії, типи залів |
| GET | /api/sport-types | |
| GET | /api/centers, /api/centers/{id} | `city` |
| GET | /api/halls, /api/halls/{id} | `sportTypeId`, `sportCenterId`, `type`, `city` |
| GET | /api/trainers, /api/trainers/{id} | `sportTypeId`, `search` |
| GET | /api/sections, /api/sections/{id} | `sportTypeId`, `level`, `ageCategory`, `sportCenterId`, `trainerId`, `city`, `search` |
| GET | /api/slots, /api/slots/{id} | `hallId`, `sectionId`, `sportTypeId`, `sportCenterId`, `type` (Hall / Section), `from`, `to`, `onlyAvailable` |

Адміністрування (роль Admin): `/api/admin/sport-types`, `/api/admin/centers`, `/api/admin/halls`, `/api/admin/trainers`, `/api/admin/sections`, `/api/admin/slots` — створення, редагування, видалення. `POST /api/admin/slots/generate` створює розклад на період за днями тижня. Зали й секції з історією замість видалення деактивуються.

Час у API передається в UTC. Часовий пояс центрів для генерації розкладу задається в `App:TimeZone` (`Europe/Kyiv`).

## Бронювання

| Метод | Шлях | Доступ |
|---|---|---|
| POST | /api/bookings | авторизовані — створити бронювання слоту (статус Pending) |
| GET | /api/bookings, /api/bookings/{id} | авторизовані — власні бронювання, фільтри `status`, `upcoming`, `from`, `to` |
| POST | /api/bookings/{id}/confirm | авторизовані — підтвердити (Confirmed) |
| POST | /api/bookings/{id}/cancel | авторизовані — скасувати |
| GET | /api/admin/bookings | адміністратор — усі бронювання, додатково `userId` |
| POST | /api/admin/bookings/{id}/cancel, /complete | адміністратор |

Перед створенням бронювання виконуються перевірки (ланцюжок обов'язків): слот активний, ще не почався і має вільні місця; у користувача немає бронювання на цей слот; вік відповідає віковій категорії секції; не перевищено ліміт активних бронювань на день. Відмова повертає 409 з полем `code`: `slot_inactive`, `slot_started`, `slot_full`, `already_booked`, `age_mismatch`, `daily_limit`, `cancellation_deadline`.

Фонова служба кожні `Booking:LifecycleIntervalMinutes` хвилин скасовує непідтверджені бронювання, старші за `Booking:PendingExpirationMinutes`, і завершує підтверджені, чиє заняття вже минуло. Інші налаштування в розділі `Booking` у `appsettings.json`: строк скасування до початку заняття та ліміт бронювань на день.

## Тести

```bash
cd backend
dotnet test
```
