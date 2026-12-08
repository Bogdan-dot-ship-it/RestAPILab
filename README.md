# TechRepairService

REST API для автоматизації обліку та управління замовленнями сервісного центру з ремонту комп'ютерної й мобільної техніки. Проєкт побудовано на базі **Clean Architecture**, **.NET 10**, **Entity Framework Core**, **MediatR (CQRS)** та **PostgreSQL** із використанням JSONB, strongly-typed ідентифікаторів та інтеграційних тестів у Docker (`Testcontainers`).

---

## Зміст
- [TechRepairService](#techrepairservice)
  - [Зміст](#зміст)
  - [Технологічний стек та архітектура](#технологічний-стек-та-архітектура)
  - [Доменна модель та структура бази даних](#доменна-модель-та-структура-бази-даних)
    - [Ролі сутностей та таблиці БД](#ролі-сутностей-та-таблиці-бд)
    - [Правила цілісності та поведінка видалення (OnDelete)](#правила-цілісності-та-поведінка-видалення-ondelete)
  - [ER-схема зв'язків між таблицями](#er-схема-звязків-між-таблицями)

---

## Технологічний стек та архітектура

Рішення розділене на 4 незалежні шари із суворим дотриманням правила залежностей (залежності спрямовані лише всередину — до `Domain`):

| Шар / Проєкт | Шлях | Відповідальність та ключові компоненти |
| :--- | :--- | :--- |
| **Domain** | `src/Domain` | Доменні сутності (`RepairOrder`, `RepairServiceType`, `RepairOrderService`, `RepairAttachment`, `Client`, `Device`, `Technician`, `RepairPart`), Value Objects (`RepairDiagnostics`), переліки (`RepairStatus`) та strongly-typed ID (`record` над `Guid`). Не має зовнішніх залежностей. |
| **Application** | `src/Application` | Бізнес-логіка за патерном CQRS (`MediatR`), команди та обробники, валідація (`FluentValidation` + `ValidationBehaviour`), функціональний обробник результатів (`LanguageExt.Either`), інтерфейси репозиторіїв, запитів, транзакцій (`IUnitOfWork`) та зовнішніх сервісів (`IEmailSendingService`, `IFileStorage`). |
| **Infrastructure** | `src/Infrastructure` | Доступ до PostgreSQL через `ApplicationDbContext` (EF Core 10 + `UseSnakeCaseNamingConvention`), Fluent API конфігурації таблиць, `jsonb`-мапінг атрибутів, каскадні обмеження, міграції БД, репозиторії, `EfUnitOfWork`, `EmailSendingService` та `LocalFileStorage`. |
| **Api** | `src/Api` | REST-контролери (`RepairOrdersController`, `RepairServiceTypesController`), DTO та мапінг, обробка помилок у форматі RFC 9457 (`ValidationExceptionFilter`, `RepairOrderErrorFactory`, `RepairServiceTypeErrorFactory`), strongly-typed конфігурація (`IOptions<ApplicationSettings>`), CORS, Swagger UI та автозапуск міграцій. |
| **Tests** | `tests/*` | `Tests.Data` (генератори тестових сутностей), `Tests.Common` (`IntegrationTestWebFactory` на базі `Testcontainers.PostgreSql`, `InMemoryEmailSendingService`, `BaseIntegrationTest`) та `Api.Tests.Integration` (24 інтеграційні тести на `xUnit` та `FluentAssertions`). |

---

## Доменна модель та структура бази даних

Усі таблиці в PostgreSQL мають іменування у стилі `snake_case`, а первинні та зовнішні ключі типізовані через `Guid`-обгортки (`RepairOrderId`, `RepairServiceTypeId`, `RepairAttachmentId`, `DeviceId`, `TechnicianId`, `ClientId`, `RepairPartId`).

### Ролі сутностей та таблиці БД

| Архітектурна роль | Доменна сутність | Таблиця БД | Ключові поля та особливості |
| :--- | :--- | :--- | :--- |
| **Main entity** | `RepairOrder` | `repair_orders` | `id` (PK), `title` (unique, 3–255), `description` (3–500), `order_number` (unique), `device_model`, `estimated_cost`, `is_urgent`, `status`, `estimated_completion_date`, `created_at`, `updated_at` (nullable), `device_id` (FK, nullable), `technician_id` (FK, nullable). |
| **Attributes (`jsonb`)** | `RepairDiagnostics` | `repair_orders.attributes` | Зберігається у колонці типу `jsonb`: `BatteryHealthPercent` (`int?`), `HasWaterDamage` (`bool?`), `VisualConditionNotes` (`string?`), `WarrantySerial` (`string?`). |
| **Group entity** | `RepairServiceType` | `repair_service_types` | `id` (PK), `name` (unique, 2–100, наприклад: «Заміна екрану», «Діагностика», «Чистка»), `created_at`. |
| **Link entity** | `RepairOrderService` | `repair_order_services` | Зв'язок *many-to-many* без сурогатного ID: складений ключ `(repair_order_id, repair_service_type_id)`. |
| **Attachment entity** | `RepairAttachment` | `repair_attachments` | `id` (PK), `original_name`, `repair_order_id` (FK). Зв'язок *one-to-many* до замовлення з фізичним збереженням файлу у `{repairOrderId}/{attachmentId}{ext}`. |
| **Довідник клієнтів** | `Client` | `clients` | `id` (PK), `full_name`, `phone`, `email`. |
| **Довідник пристроїв** | `Device` | `devices` | `id` (PK), `device_type`, `brand`, `model`, `serial_number`, `client_id` (FK). |
| **Довідник майстрів** | `Technician` | `technicians` | `id` (PK), `full_name`, `specialization`, `phone`, `is_active`. |
| **Довідник запчастин** | `RepairPart` | `repair_parts` | `id` (PK), `name`, `part_number`, `quantity`, `unit_price`, `repair_order_id` (FK). |

### Правила цілісності та поведінка видалення (OnDelete)

| Зв'язок | Таблиця-джерело → Цільова таблиця | Поведінка `OnDelete` | Бізнес-пояснення |
| :--- | :--- | :--- | :--- |
| **Link → Main** | `repair_order_services` → `repair_orders` | `Cascade` | При видаленні замовлення автоматично видаляються всі його прив'язки до видів робіт. |
| **Link → Group** | `repair_order_services` → `repair_service_types` | `Restrict` | Забороняє видалення виду робіт, якщо він використовується хоча б в одному замовленні. |
| **Attachment → Main** | `repair_attachments` → `repair_orders` | `Cascade` | Усі прикріплені фото/документи видаляються разом із замовленням. |
| **Order → Device** | `repair_orders` → `devices` | `SetNull` | Видалення картки пристрою не знищує історію фінансових замовлень. |
| **Order → Technician** | `repair_orders` → `technicians` | `SetNull` | Звільнення/видалення майстра залишає замовлення в системі без призначеного виконавця. |
| **Device → Client** | `devices` → `clients` | `Cascade` | При видаленні клієнта видаляються зареєстровані на нього пристрої. |

---

## ER-схема зв'язків між таблицями

```mermaid
erDiagram
    CLIENTS ||--o{ DEVICES : "owns (Cascade)"
    DEVICES ||--o{ REPAIR_ORDERS : "serviced in (SetNull)"
    TECHNICIANS ||--o{ REPAIR_ORDERS : "assigned to (SetNull)"
    REPAIR_ORDERS ||--o{ REPAIR_PARTS : "uses parts (Cascade)"
    REPAIR_ORDERS ||--o{ REPAIR_ATTACHMENTS : "has files (Cascade)"
    REPAIR_ORDERS ||--o{ REPAIR_ORDER_SERVICES : "has links (Cascade)"
    REPAIR_SERVICE_TYPES ||--o{ REPAIR_ORDER_SERVICES : "categorizes (Restrict)"

    CLIENTS {
        uuid id PK
        varchar full_name
        varchar phone
        varchar email
    }

    DEVICES {
        uuid id PK
        varchar device_type
        varchar brand
        varchar model
        varchar serial_number
        uuid client_id FK
    }

    TECHNICIANS {
        uuid id PK
        varchar full_name
        varchar specialization
        varchar phone
        boolean is_active
    }

    REPAIR_ORDERS {
        uuid id PK
        varchar title UK
        varchar description
        varchar order_number UK
        varchar device_model
        numeric estimated_cost
        boolean is_urgent
        varchar status
        timestamptz estimated_completion_date
        timestamptz created_at
        timestamptz updated_at
        jsonb attributes
        uuid device_id FK
        uuid technician_id FK
    }

    REPAIR_SERVICE_