# SportsBooking

Онлайн-сервіс бронювання спортивних залів та секцій. Курсова робота з дисципліни «Документування програмного забезпечення та шаблони проектування», варіант 1.

## Технології

- Бекенд: .NET 8, ASP.NET Core Web API, EF Core, SQLite
- Фронтенд: React 19, TypeScript, Vite, React Router, Axios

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

## Документація

Опис проєктування з поясненнями: [docs/DESIGN.md](docs/DESIGN.md).

| Діаграма | Файл |
|---|---|
| Use Case: гість і клієнт | [use-cases-client.png](docs/images/use-cases-client.png) |
| Use Case: адміністратор і автоматичні процеси | [use-cases-admin.png](docs/images/use-cases-admin.png) |
| Діаграма класів системи з позначеними шаблонами GoF | [class-overview.png](docs/images/class-overview.png) |
| Бронювання: Facade, Builder, Chain of Responsibility, State | [patterns-booking.png](docs/images/patterns-booking.png) |
| Ціна й абонементи: Decorator, Strategy, Factory Method | [patterns-pricing.png](docs/images/patterns-pricing.png) |
| Оплата, події, сповіщення: Adapter, Observer, Template Method | [patterns-events.png](docs/images/patterns-events.png) |
| Доменна модель і таблиці БД | [domain-model.png](docs/images/domain-model.png) |
| Архітектура | [architecture.png](docs/images/architecture.png) |
| Послідовність бронювання з оплатою | [booking-sequence.png](docs/images/booking-sequence.png) |
| Стани бронювання | [booking-states.png](docs/images/booking-states.png) |

Вихідні файли PlantUML — у `docs/diagrams`, кожне зображення є також у форматі SVG.

![Діаграма класів](docs/images/class-overview.png)

## Запуск

Потрібно: .NET 8 SDK, Node.js 20+, git.

Покроково з нуля:

1. Завантажте репозиторій і перейдіть у теку проєкту.
2. Запустіть бекенд (команда нижче). При першому старті він створить файл бази SQLite, застосує міграції і заповнить демо-даними.
3. В іншому терміналі встановіть залежності фронтенду й запустіть його.
4. Відкрийте http://localhost:5173 і увійдіть тестовим клієнтом або адміністратором (облікові записи в розділі «Автентифікація»). Для оплати оберіть тестову картку.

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

Застосунок: http://localhost:5173. Запити до `/api` Vite перенаправляє на бекенд, тому бекенд має бути запущений.

## Фронтенд

```
frontend/src/
  api/          клієнт Axios із JWT, типи DTO, запити до API
  auth/         контекст авторизації, захист маршрутів
  components/   макет, картки, фільтри, розклад, форми, модальні вікна, бронювання й оплата
  lib/          форматування дат і цін, хуки завантаження й фільтрів, лічильник сповіщень
  pages/        сторінки каталогу
  pages/account/ особистий кабінет
  pages/admin/  адмін-панель
  router.tsx    маршрути
```

| Сторінка | Шлях |
|---|---|
| Головна: акції, види спорту, найближчі заняття | / |
| Секції з фільтрами за видом спорту, рівнем, віком, містом, центром і пошуком | /sections |
| Секція: опис, тренер, розклад | /sections/:id |
| Оренда залів з фільтрами за типом, видом спорту, містом | /halls, /halls/:id |
| Спортивні центри | /centers, /centers/:id |
| Тренери | /trainers, /trainers/:id |
| Вхід, реєстрація | /login, /register |
| Кабінет: картка, найближчі заняття, абонементи, нові сповіщення | /account |
| Мої бронювання: майбутні, усі, за статусом; оплата, підтвердження, скасування | /account/bookings |
| Абонементи: тарифи, оформлення, оплата, скасування неоплаченого | /account/memberships |
| Картка лояльності: баланс, переваги, порівняння карток, історія балів | /account/loyalty |
| Платежі | /account/payments |
| Сповіщення: прочитати, прочитати всі, видалити | /account/notifications |
| Профіль: фото, особисті дані, дата народження, вподобання, зміна пароля | /account/profile |

Кнопка «Забронювати» є в розкладі секції та залу. Діалог показує ціну з усіма знижками, дає списати бонуси повзунком і після створення бронювання відкриває оплату. Безкоштовне бронювання (за абонементом або повністю бонусами) одразу підтверджується. Оплата йде через навчальний шлюз FakePay: можна обрати тестову картку, що пройде, або картку, яку відхилить банк. Кількість непрочитаних сповіщень видно на дзвіночку в шапці; вона оновлюється при переході між сторінками та щохвилини.

Адмін-панель доступна лише адміністратору за адресою `/admin`; після входу адміністратор потрапляє одразу туди, а клієнтський кабінет для нього недоступний.

| Розділ адмін-панелі | Шлях |
|---|---|
| Огляд: заняття сьогодні, майбутні бронювання, надходження за місяць, заповненість на тиждень; ручний запуск обробки бронювань | /admin |
| Розклад по тижнях для секції або залу: додати слот, згенерувати за днями тижня, перенести, видалити | /admin/schedule |
| Бронювання з фільтрами за статусом, днем і клієнтом: позначити відвіданим, скасувати з причиною | /admin/bookings |
| Платежі з фільтром за статусом і підсумками | /admin/payments |
| Центри, зали, секції, тренери, види спорту: створення, редагування, видалення або деактивація | /admin/centers, /admin/halls, /admin/sections, /admin/trainers, /admin/sport-types |
| Користувачі: пошук, зміна ролі | /admin/users |
| Картки лояльності: пошук, зміна типу, ручне нарахування чи списання бонусів з історією | /admin/loyalty |
| Акції: створення, редагування, увімкнення та вимкнення | /admin/promotions |
| Розсилка оголошення всім клієнтам і запуск нагадувань | /admin/announcements |

Час у формах адмін-панелі вводиться за Києвом і перед відправкою переводиться в UTC (`src/lib/kyivTime.ts`). Відомі повідомлення сервера про помилки перекладаються українською в `src/api/client.ts`.

Фільтри зберігаються в адресі сторінки, тож посиланням можна поділитися. Токен зберігається в `localStorage`. Якщо сервер відповідає 401, користувач виходить із системи. Помилки API, зокрема коди відмов бронювання й оплати, показуються українською.

Перевірка коду:

```bash
cd frontend
npm run build
npm run lint
```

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

Фото профілю завантажується як `multipart/form-data` у поле `file`: JPEG, PNG або WebP до 2 МБ. Тип перевіряється за вмістом файлу, а не за розширенням. Файли зберігаються в теці `Storage:UploadsPath` (за замовчуванням `backend/SportsBooking.Api/uploads`, вона не потрапляє в git) і віддаються за адресою `/uploads/avatars/...`. Старе фото видаляється, коли користувач завантажує нове.

Ключ підпису токенів задається в `Jwt:SigningKey` (`appsettings.json`). Для розгортання замініть його на власний, щонайменше 32 символи.

| Метод | Шлях | Доступ |
|---|---|---|
| POST | /api/auth/register | усі |
| POST | /api/auth/login | усі |
| GET | /api/auth/me | авторизовані |
| GET, PUT | /api/profile | авторизовані |
| PUT | /api/profile/password | авторизовані |
| POST, DELETE | /api/profile/photo | авторизовані |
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

## Ціна, оплата й абонементи

Ціну бронювання розраховує базовий калькулятор, обгорнутий декораторами в такому порядку:

1. абонемент — повністю покриває заняття в секції, якщо в користувача є оплачений дійсний абонемент;
2. картка Premium — безкоштовний басейн;
3. знижка картки лояльності (стратегія за типом картки: Standard 0%, Premium 10%, Corporate 15%);
4. найвигідніша активна акція для виду спорту;
5. оплата бонусними балами.

Кожна знижка застосовується до вже зменшеної ціни, ціна не опускається нижче нуля. `GET /api/bookings/quote?timeSlotId=...` показує розрахунок до бронювання.

Безкоштовне бронювання підтверджується через `POST /api/bookings/{id}/confirm`, платне — оплатою `POST /api/bookings/{id}/pay`. Скасування оплаченого бронювання повертає кошти, а скасування бронювання за абонементом повертає відвідування.

| Метод | Шлях | Доступ |
|---|---|---|
| GET | /api/memberships/plans | усі — разовий, місячний, корпоративний |
| GET, POST | /api/memberships | авторизовані — власні абонементи, оформлення (корпоративний вимагає `companyName`) |
| POST | /api/memberships/{id}/pay | авторизовані |
| POST | /api/memberships/{id}/cancel | авторизовані — лише неоплачений |
| POST | /api/bookings/{id}/pay | авторизовані |
| GET | /api/payments | авторизовані — власні платежі |
| GET | /api/admin/payments | адміністратор, фільтр `status` |

Плани абонементів налаштовуються в розділі `Memberships` у `appsettings.json`.

Оплата йде через інтерфейс `IPaymentGateway`. Його реалізація `FakePayGatewayAdapter` — адаптер до навчального платіжного клієнта `FakePayClient`, який працює в сумах у копійках і має власні статуси. Тестові токени карток:

| Токен | Результат |
|---|---|
| `tok_visa` (будь-який `tok_...`) | успішна оплата |
| `tok_declined` | `card_declined` |
| `tok_insufficient_funds` | `insufficient_funds` |
| `tok_expired` | `expired_card` |

Відхилена оплата повертає 402 з полем `code`, бронювання лишається в статусі Pending.

## Картки лояльності й бонуси

Кожен користувач отримує картку Standard з вітальним бонусом під час реєстрації. Умови карток:

| Картка | Знижка | Бали за заняття | Додатково |
|---|---|---|---|
| Standard | 0% | 10 + 5% від сплаченої суми | — |
| Premium | 10% | 20 + 10% | безкоштовний басейн |
| Corporate | 15% | 15 + 3% | — |

Картка змінюється автоматично:

- Standard стає Premium, коли загалом нараховано `Loyalty:PremiumThreshold` балів (за замовчуванням 500);
- після оплати корпоративного абонемента картка стає Corporate;
- адміністратор може змінити тип картки вручну.

Бали нараховуються, коли бронювання завершується. Під час бронювання можна оплатити балами частину ціни: 1 бал = 1 грн, не більше `Loyalty:MaxBonusSharePercent` відсотків ціни. Кількість балів передається в полі `bonusPoints` запиту на бронювання або в параметрі `bonusPoints` запиту `quote`. Скасування бронювання повертає списані бали.

Нарахування, повернення балів і зміна типу картки відбуваються в обробниках доменних подій (Observer): `BookingCompleted`, `BookingCancelled`, `BonusPointsAccrued`, `MembershipPaid`, `UserRegistered`.

| Метод | Шлях | Доступ |
|---|---|---|
| GET | /api/loyalty/benefits | усі — умови карток |
| GET | /api/loyalty/card | авторизовані — картка, баланс, останні операції |
| GET | /api/loyalty/transactions | авторизовані — усі операції з балами |
| GET | /api/admin/loyalty-cards, /{id} | адміністратор, фільтри `type`, `search` (номер, email, ім'я) |
| PUT | /api/admin/loyalty-cards/{id}/type | адміністратор |
| POST | /api/admin/loyalty-cards/{id}/bonus | адміністратор — нарахувати або списати бали з поясненням |

## Сповіщення та акції

Сповіщення зберігаються в базі й відображаються в особистому кабінеті. Кожне також надсилається через канали доставки `INotificationDeliveryChannel`; навчальна реалізація `EmailLogNotificationChannel` записує лист у журнал.

Усі сповіщення успадковують `NotificationTemplate<TContext>` (Template Method). Базовий клас задає однаковий алгоритм надсилання:

1. знайти одержувачів;
2. скласти заголовок і текст;
3. перевірити, чи потрібно надсилати;
4. зберегти сповіщення й доставити його каналами.

Конкретні класи визначають лише окремі кроки. Проміжні класи `PersonalNotificationTemplate` (один користувач) і `BroadcastNotificationTemplate` (усі клієнти) реалізують пошук одержувачів.

| Сповіщення | Коли надсилається |
|---|---|
| BookingConfirmed, BookingCancelled | підтвердження або скасування бронювання |
| TrainingReminder | за `Notifications:ReminderHoursBefore` годин до заняття, один раз на бронювання |
| BonusAccrued, CardUpgraded | нарахування балів, зміна типу картки |
| NewSection, Promotion | створення секції чи акції — усім клієнтам |
| Announcement | оголошення адміністратора — усім клієнтам |

Нагадування надсилає фонова служба кожні `Notifications:ReminderIntervalMinutes` хвилин; адміністратор може запустити розсилку вручну.

| Метод | Шлях | Доступ |
|---|---|---|
| GET | /api/notifications | авторизовані, фільтри `unreadOnly`, `type`, `take` |
| GET | /api/notifications/unread-count | авторизовані |
| POST | /api/notifications/{id}/read, /api/notifications/read-all | авторизовані |
| DELETE | /api/notifications/{id} | авторизовані |
| GET | /api/promotions | усі — активні й майбутні акції |
| GET, POST | /api/admin/promotions | адміністратор, фільтри `isActive`, `sportTypeId` |
| GET, PUT, DELETE | /api/admin/promotions/{id} | адміністратор |
| POST | /api/admin/promotions/{id}/activate, /deactivate | адміністратор |
| POST | /api/admin/notifications/announcements | адміністратор |
| POST | /api/admin/notifications/send-reminders | адміністратор |

## Тести

### Бекенд (xUnit, 123 тести)

```bash
cd backend
dotnet test
```

Покриття коду (звіт Cobertura з'явиться в `TestResults/`):

```bash
cd backend
dotnet test --collect:"XPlat Code Coverage"
```

Покриття без міграцій: рядки 95,9 %, гілки 83,4 % (Domain 95 %, Application 97 %, Infrastructure 94 %, Api 92 % рядків).

| Тека | Що перевіряється |
|---|---|
| `Domain` | State (переходи статусів бронювання), правила сутностей, картка лояльності, Guard |
| `Bookings` | Chain of Responsibility (валідація бронювання), Builder, Decorator і Strategy (ціна), Factory Method (абонементи), автоматичне скасування й завершення |
| `Payments` | Adapter над FakePay: успіх, відмови, повернення |
| `Notifications` | Template Method: порядок кроків, отримувачі, київський час |
| `Persistence` | SQLite: сидер, збереження дат і цін, Observer (події після збереження), конкурентне бронювання |
| `Infrastructure` | Фонові задачі (запуск одразу після старту, стійкість до помилок), файлове сховище й захист від виходу за теку |
| `Users`, `Security` | Перевірка фото за вмістом файлу, хешування паролів |
| `Api` | Наскрізні сценарії через HTTP на окремій тимчасовій базі: авторизація й ролі, каталог, бронювання, оплата, абонементи, бонуси, сповіщення, фото, адмін-панель |

### Фронтенд (Vitest + Testing Library, 54 тести)

```bash
cd frontend
npm test
npm run test:coverage
```

| Файл | Що перевіряється |
|---|---|
| `lib/kyivTime.test.ts` | Переведення київського часу в UTC і назад, зокрема в дні переходу на літній і зимовий час |
| `lib/format.test.ts`, `lib/text.test.ts` | Відмінки числівників, гроші, дати за Києвом, безпечне перенаправлення після входу |
| `api/client.test.ts` | Переклад помилок сервера українською, токен у запитах, вихід із системи після 401 |
| `auth/guards.test.tsx` | Доступ до кабінету й адмін-панелі для гостя, клієнта й адміністратора |
| `components/components.test.tsx` | Розрахунок ціни, форма оплати з відмовою та повтором, діалог підтвердження |
| `components/BookingDialog.test.tsx` | Бронювання з бонусами й оплатою, обмеження кількості балів, безкоштовне бронювання за абонементом |

Тести фронтенду покривають логіку, клієнт API, захист маршрутів і сценарій бронювання; сторінки каталогу, кабінету й адмін-панелі перевірялися вручну в браузері, тому загальне покриття фронтенду невелике (близько 17 % рядків).
