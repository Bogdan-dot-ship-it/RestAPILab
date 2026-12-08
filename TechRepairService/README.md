# TechRepairService

REST API сервісного центру з ремонту техніки, побудований на базі **Clean Architecture**, **.NET 10**, **EF Core** та **PostgreSQL**.

## Доменна модель та архітектурні ролі

* **Main entity (`RepairOrder`)** — замовлення на ремонт (`Title`, `Description`, `OrderNumber`, `DeviceModel`, `EstimatedCost`, `IsUrgent`, `Status`, `EstimatedCompletionDate`, `CreatedAt`, `UpdatedAt`).
* **Group entity (`RepairServiceType`)** — категорія/вид сервісної роботи (`Name`, `CreatedAt`).
* **Link entity (`RepairOrderService`)** — зв'язок *many-to-many* між замовленнями та видами робіт зі складеним первинним ключем `(RepairOrderId, RepairServiceTypeId)` без сурогатного ID.
* **Attachment entity (`RepairAttachment`)** — вкладені фото/документи ремонту (`OriginalName`, `RepairOrderId`, зв'язок *one-to-many* із каскадним видаленням).
* **Attributes (`RepairDiagnostics`)** — діагностичні параметри пристрою (`BatteryHealthPercent`, `HasWaterDamage`, `VisualConditionNotes`, `WarrantySerial`), збережені у колонці PostgreSQL типу `jsonb`.
* **Довідники:** `Client`, `Device`, `Technician`, `RepairPart` зі strongly-typed ідентифікаторами (`record` над `Guid`).

## Основні ендпоінти

* `POST /repair-service-types` — створення виду робіт
* `GET /repair-service-types` та `GET /repair-service-types/{id}` — перегляд видів робіт
* `GET /repair-orders` та `GET /repair-orders/{id}` — перегляд замовлень разом із призначеними роботами, атрибутами та вкладеннями
* `POST /repair-orders` — створення замовлення з перевіркою існування груп та відправкою email-сповіщення
* `PUT /repair-orders` / `PUT /repair-orders/{id}` — транзакційне оновлення деталей замовлення та ресинхронізація зв'язків *many-to-many*
* `DELETE /repair-orders/{id}` — видалення замовлення з каскадним видаленням зв'язків і вкладень
* `POST /repair-orders/{id}/images` — завантаження фото/документів (`multipart/form-data`)
* `POST /repair-orders/filter` — динамічна фільтрація замовлень

## Запуск проєкту та тестів

### Локальний запуск API
1. Налаштуйте рядок підключення `DefaultConnection` у `src/Api/appsettings.Development.json`.
2. Запустіть застосунок (міграції застосовуються автоматично при старті):
   ```powershell
   dotnet run --project src\Api\Api.csproj