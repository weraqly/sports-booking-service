# Проєктування системи SportsBooking

Онлайн-сервіс бронювання спортивних залів і секцій: мережа спортивних центрів, каталог секцій і тренерів, онлайн-бронювання з оплатою, абонементи, картки лояльності з бонусами та сповіщення.

Вихідні тексти діаграм лежать у [`docs/diagrams`](diagrams) (PlantUML), готові зображення — у [`docs/images`](images) у форматах PNG і SVG. Щоб перегенерувати їх:

```bash
cd docs/diagrams
PLANTUML_LIMIT_SIZE=16384 plantuml -tpng -o ../images *.puml
PLANTUML_LIMIT_SIZE=16384 plantuml -tsvg -o ../images *.puml
```

## 1. Аналіз предметної області

| Вимога завдання | Як реалізовано |
|---|---|
| Каталог залів і секцій, фільтри за видом спорту, рівнем, віком | Сутності `SportCenter`, `Hall`, `Section`, `Trainer`, `SportType`, `TimeSlot`; публічні сторінки з фільтрами в адресі |
| Резервування залу або місця в секції на дату й час | `Booking` на конкретний `TimeSlot` (слот залу або заняття секції) з лічильником зайнятих місць |
| Підтвердження замовлення | Стан `Confirmed` після оплати або підтвердження безкоштовного бронювання |
| Історія бронювань, профіль (контакти, фото, переваги) | Особистий кабінет `/account`, завантаження фото з перевіркою вмісту файлу |
| Абонементи: разові, місячні, корпоративні | `Membership` трьох типів, створюються фабриками |
| Картки: стандартна, преміум, корпоративна; преміум — безкоштовний басейн | `LoyaltyCard` з типом, стратегії ціни для кожного типу, декоратор безкоштовного басейну |
| Бонусні бали за кожне бронювання | Нарахування після завершення заняття, списання балами до 50 % ціни |
| Нагадування, нові секції й акції, нарахування бонусів | Сповіщення через Template Method, нагадування — фоновою службою |
| Адмін-частина | Панель `/admin`: каталог, розклад, бронювання, платежі, акції, картки, користувачі, розсилки |

Актори системи:

- **Гість** — переглядає каталог і акції, реєструється, входить.
- **Клієнт** — усе, що гість, а також бронює, оплачує, оформлює абонементи, керує профілем, бачить картку й сповіщення.
- **Адміністратор** — керує каталогом, розкладом, бронюваннями, акціями, картками й ролями, розсилає оголошення.
- **Планувальник** — фонові служби, що скасовують неоплачені бронювання, завершують минулі й надсилають нагадування.
- **Платіжний шлюз FakePay** — зовнішня система, що списує та повертає кошти.

## 2. Use Case діаграми

![Use Case: гість і клієнт](images/use-cases-client.png)

Клієнт успадковує всі можливості гостя. «Забронювати місце» завжди включає розрахунок ціни (`include`), а оплата, списання балів і підтвердження безкоштовного бронювання — це розширення (`extend`), бо вони залежать від ціни: бронювання за абонементом не потребує оплати. Скасування включає повернення коштів і балів, у якому бере участь платіжний шлюз.

![Use Case: адміністратор і автоматичні процеси](images/use-cases-admin.png)

Позначення відвідування адміністратором і автоматичне завершення минулих бронювань включають нарахування бонусів; нарахування може розширитися підвищенням рівня картки. Створення секції чи акції розширюється розсилкою сповіщень. Усі автоматичні дії закінчуються тим, що клієнт отримує сповіщення.

## 3. Архітектура

![Архітектура](images/architecture.png)

Бекенд побудовано за Clean Architecture. Залежності спрямовані всередину:

| Проєкт | Відповідальність | Від чого залежить |
|---|---|---|
| `SportsBooking.Domain` | Сутності, бізнес-правила, стани бронювання, доменні події | ні від чого |
| `SportsBooking.Application` | Сценарії використання: сервіси, фасад, DTO, валідація, ціноутворення, сповіщення; інтерфейси репозиторіїв і зовнішніх служб | Domain |
| `SportsBooking.Infrastructure` | EF Core і SQLite, репозиторії, Unit of Work, диспетчер подій, адаптер FakePay, файлове сховище, хешування паролів, JWT, фонові служби | Application, Domain |
| `SportsBooking.Api` | REST-контролери, автентифікація, перетворення винятків на ProblemDetails, Swagger | Application, Infrastructure (лише для реєстрації в DI) |
| `SportsBooking.Tests` | xUnit: модульні тести шаблонів і наскрізні тести API | усі |

Фронтенд — односторінковий застосунок React, що звертається до REST API через Axios із JWT-токеном.

## 4. Доменна модель і база даних

![Доменна модель](images/domain-model.png)

Кожна сутність відповідає таблиці SQLite. `AggregateRoot` (User, Booking, LoyaltyCard, Membership, Section, Promotion) накопичує доменні події, які публікуються після збереження. Сутності не мають публічних сеттерів: стан змінюється лише методами, що перевіряють інваріанти (наприклад, `TimeSlot.Reserve()` не дає перевищити місткість, `LoyaltyCard.Redeem()` — списати більше балів, ніж є на балансі).

## 5. Діаграма класів із шаблонами GoF

![Діаграма класів](images/class-overview.png)

Кольори на всіх діаграмах класів однакові, назва шаблону також підписана стереотипом над назвою класу:

| Колір | Шаблон | Тип | Де в коді |
|---|---|---|---|
| помаранчевий | Facade | структурний | `Application/Bookings/BookingFacade.cs` |
| жовтий | Builder | породжувальний | `Application/Bookings/BookingBuilder.cs` |
| зелений | Chain of Responsibility | поведінковий | `Application/Bookings/Validation` |
| синій | State | поведінковий | `Domain/Bookings/States` |
| фіолетовий | Decorator | структурний | `Application/Bookings/Pricing` |
| рожевий | Strategy | поведінковий | `Application/Bookings/Pricing/Strategies` |
| коричневий | Factory Method | породжувальний | `Application/Memberships/Factories` |
| блакитний | Adapter | структурний | `Infrastructure/Payments` |
| салатовий | Observer | поведінковий | `Domain/Common/AggregateRoot.cs`, `Infrastructure/Events`, `*/Handlers` |
| червоний | Template Method | поведінковий | `Application/Notifications` |

### Як шаблони працюють разом

Одне бронювання з оплатою проходить через сім шаблонів:

![Послідовність бронювання](images/booking-sequence.png)

1. Контролер викликає єдиний метод **фасаду** `BookingFacade.CreateAsync`.
2. Фасад запускає **ланцюжок обов'язків** перевірок.
3. **Декоратори** рахують ціну, а один із них питає **стратегію** картки лояльності.
4. **Будівельник** збирає об'єкт `Booking`.
5. Оплата йде через **адаптер** платіжного шлюзу.
6. Бронювання змінює **стан** з `Pending` на `Confirmed`.
7. Після збереження **спостерігачі** реагують на події: нараховують бонуси й надсилають сповіщення, побудовані за **шаблонним методом**.

### 5.1. Бронювання: Facade, Builder, Chain of Responsibility, State

![Бронювання](images/patterns-booking.png)

**Facade.** Створення бронювання потребує десятка служб: репозиторіїв користувачів, слотів, бронювань, карток, абонементів, а також ланцюжка перевірок, калькулятора ціни, оплати, Unit of Work і годинника. `IBookingFacade` ховає цю взаємодію за кількома методами (`QuoteAsync`, `CreateAsync`, `ConfirmAsync`, `CancelAsync`, `CompleteAsync`). Контролери клієнта й адміністратора та фонова служба працюють лише з фасадом і не знають порядку кроків.

**Builder.** `Booking` має багато полів, частина яких залежить від типу слоту (зал чи секція) і від розрахунку ціни. `BookingBuilder` збирає бронювання покроково (`ForUser`, `ForSlot`, `WithPrice`, `WithNotes`, `CreatedAt`), а `Build()` перевіряє, що задано все обов'язкове, і повертає бронювання в стані `Pending`; конструктор `Booking` додає подію `BookingCreatedEvent`.

**Chain of Responsibility.** Перед бронюванням потрібно виконати незалежні перевірки, кожна з власним кодом відмови. Вони оформлені окремими ланками з абстрактного `BookingValidationHandler`:

1. `SlotAvailabilityHandler` — слот активний, ще не почався і має вільні місця;
2. `DuplicateBookingHandler` — у клієнта ще немає бронювання на цей слот;
3. `AgeRestrictionHandler` — вік клієнта відповідає віковій категорії секції;
4. `DailyLimitHandler` — не перевищено ліміт активних бронювань на день.

`BookingValidationChain` з'єднує їх через `SetNext`. Нову перевірку можна додати новим класом без змін у фасаді (принцип відкритості/закритості).

**State.** Поведінка бронювання залежить від статусу: оплатити можна лише `Pending`, скасувати — `Pending` чи `Confirmed`, позначити відвідування — лише `Confirmed`. Замість розгалужень за статусом `Booking` делегує виклики `Confirm`, `Cancel`, `Complete` об'єкту стану (`PendingState`, `ConfirmedState`, `CompletedState`, `CancelledState`). Недозволений перехід кидає `DomainException`. Стани не мають полів, тому `BookingStateFactory` повертає спільні екземпляри.

![Стани бронювання](images/booking-states.png)

### 5.2. Ціна й абонементи: Decorator, Strategy, Factory Method

![Ціна й абонементи](images/patterns-pricing.png)

**Decorator.** Знижки накладаються послідовно, і кожна залежить від уже зменшеної ціни. `BasePriceCalculator` бере ціну слоту, а декоратори обгортають його й додають до `PriceQuote` рядок з поясненням:

1. `MembershipCoverageDecorator` — заняття в секції безкоштовне за дійсним абонементом;
2. `PremiumPoolAccessDecorator` — басейн безкоштовний для картки Premium;
3. `LoyaltyDiscountDecorator` — знижка за типом картки;
4. `PromotionDiscountDecorator` — найвигідніша активна акція;
5. `BonusPointsDecorator` — оплата балами в межах дозволеної частки.

Порядок задано в одному місці, `BookingPriceCalculatorFactory`. Тому той самий розрахунок показується клієнту до бронювання й записується в бронювання.

**Strategy.** Правила картки лояльності (відсоток знижки, відсоток бонусу, бали за відвідування) різні для Standard, Premium і Corporate. Кожен тип — окрема стратегія, `LoyaltyPricingStrategyResolver` вибирає її за типом картки. Стратегію використовують два клієнти: декоратор знижки й обробник `AccrueBonusOnBookingCompleted`, що нараховує бали.

**Factory Method.** Абонементи різняться назвою, строком дії, кількістю відвідувань і обов'язковою назвою компанії для корпоративного. Абстрактний `MembershipFactory` задає загальний алгоритм `Create` (ціна та тривалість з налаштувань), а підкласи `SingleVisitMembershipFactory`, `MonthlyMembershipFactory`, `CorporateMembershipFactory` перевизначають фабричний метод `CreateMembership`. `MembershipService` отримує потрібну фабрику через `IMembershipFactoryProvider` і не знає конкретних типів.

### 5.3. Оплата, події й сповіщення: Adapter, Observer, Template Method

![Оплата, події й сповіщення](images/patterns-events.png)

**Adapter.** Навчальний платіжний клієнт `FakePayClient` має власний інтерфейс: суми в копійках, рядкові статуси, коди відмов. Застосунок працює з власним `IPaymentGateway` (`ChargeAsync`, `RefundAsync`), а `FakePayGatewayAdapter` перетворює одне на інше. Справжній платіжний провайдер підключається новим адаптером без змін у `PaymentService`.

**Observer.** Агрегати додають доменні події (`BookingConfirmedEvent`, `BookingCompletedEvent`, `BonusPointsAccruedEvent` тощо). `UnitOfWork` спершу зберігає зміни, потім передає події `DomainEventDispatcher`, а той викликає всіх зареєстрованих `IDomainEventHandler<TEvent>`. Так бронювання не знає про бонуси, а картка — про сповіщення:

| Подія | Спостерігачі |
|---|---|
| `UserRegisteredEvent` | видача картки Standard з вітальним бонусом |
| `BookingCompletedEvent` | нарахування бонусів |
| `BookingCancelledEvent` | повернення списаних балів, сповіщення |
| `BonusPointsAccruedEvent` | підвищення картки до Premium, сповіщення |
| `MembershipPaidEvent` | картка Corporate після корпоративного абонемента |
| `BookingConfirmedEvent`, `LoyaltyCardUpgradedEvent`, `SectionCreatedEvent`, `PromotionStartedEvent` | сповіщення |

Якщо обробники породжують нові події (нарахування балів веде до підвищення картки), `UnitOfWork` зберігає зміни й розсилає їх у наступному раунді, до п'яти раундів за один виклик.

**Template Method.** Усі вісім видів сповіщень надсилаються однаково, змінюються лише одержувачі й текст. `NotificationTemplate<TContext>.SendAsync` фіксує алгоритм: знайти одержувачів, скласти заголовок, для кожного перевірити, чи потрібно надсилати, скласти текст, зберегти й передати всім каналам доставки. Проміжні класи `PersonalNotificationTemplate` (один клієнт) і `BroadcastNotificationTemplate` (усі клієнти) реалізують пошук одержувачів, кінцеві класи — лише заголовок і текст.

## 6. GRASP і SOLID

| Принцип | Приклад у проєкті |
|---|---|
| Information Expert | `TimeSlot` сам рахує вільні місця, `Membership.IsValidAt` перевіряє дійсність, `Promotion.IsApplicable` — чи діє акція |
| Creator | `BookingBuilder` створює `Booking`, фабрики — абонементи, `Payment.ForBooking` — платіж |
| Controller | REST-контролери лише приймають запит і передають фасаду чи сервісу |
| Low Coupling / Indirection | Application залежить від інтерфейсів (`IPaymentGateway`, `IFileStorage`, `IDateTimeProvider`), реалізації — в Infrastructure |
| Protected Variations | Платіжний шлюз, канали доставки, правила карток закриті інтерфейсами |
| Single Responsibility | Кожна перевірка, декоратор, стратегія й шаблон сповіщення — окремий клас |
| Open/Closed | Нова перевірка, знижка, тип картки чи сповіщення додається новим класом |
| Liskov Substitution | Будь-який декоратор чи стан підставляється замість свого інтерфейсу |
| Interface Segregation | Окремі інтерфейси сервісів клієнта й адміністратора (`IHallAdminService`, `ICatalogQueries` тощо) |
| Dependency Inversion | Усі залежності приходять через конструктор і реєструються в контейнері DI |

## 7. Технологічний стек

| Частина | Технології |
|---|---|
| Бекенд | .NET 8, ASP.NET Core Web API, EF Core 8, SQLite, JWT Bearer, PBKDF2 для паролів, Swagger |
| Фронтенд | React 19, TypeScript, Vite, React Router, Axios, oxlint |
| Тести | xUnit, WebApplicationFactory, coverlet; Vitest, Testing Library, jsdom |
| Документація | PlantUML |

## 8. Основні модулі

### Бекенд

| Модуль | Класи |
|---|---|
| Автентифікація | `AuthService`, `JwtTokenService`, `Pbkdf2PasswordHasher`, `CurrentUser` |
| Каталог | `CatalogQueries` (читання з фільтрами), `*AdminService` для центрів, залів, секцій, тренерів, видів спорту й розкладу |
| Бронювання | `BookingFacade`, `BookingBuilder`, ланцюжок перевірок, `BookingLifecycleService` і `BookingLifecycleWorker` |
| Ціна | Декоратори, стратегії карток, `BookingPriceCalculatorFactory` |
| Оплата | `PaymentService`, `FakePayGatewayAdapter`, `FakePayClient` |
| Абонементи | `MembershipService`, фабрики абонементів |
| Лояльність | `LoyaltyService`, `LoyaltyCardIssuer`, обробники подій у `Loyalty/Handlers` |
| Сповіщення | `NotificationTemplate` і нащадки, `NotificationService`, `TrainingReminderService` і `TrainingReminderWorker`, `EmailLogNotificationChannel` |
| Акції | `PromotionService` |
| Профіль | `ProfileService`, `ProfilePhotoPolicy`, `LocalFileStorage` |
| Збереження | `AppDbContext`, конфігурації сутностей, `Repository<T>`, `UnitOfWork`, `DomainEventDispatcher`, міграції, `DatabaseInitializer`, `DataSeeder` |
| API | 10 публічних і 12 адміністративних контролерів, обробник винятків, що повертає ProblemDetails |

### Фронтенд

| Тека | Вміст |
|---|---|
| `src/api` | Клієнт Axios із токеном і перекладом помилок, типи DTO, запити до каталогу, кабінету й адмін-панелі |
| `src/auth` | Контекст авторизації, захист маршрутів для клієнта й адміністратора |
| `src/components` | Макет, картки каталогу, фільтри, розклад, діалог бронювання, форма оплати, розрахунок ціни, модальні вікна |
| `src/lib` | Форматування, київський час, хуки завантаження й дій, лічильник сповіщень |
| `src/pages` | Каталог, кабінет клієнта (`account`), адмін-панель (`admin`) |
