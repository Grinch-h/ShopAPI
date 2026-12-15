# ShopAPI: исправления по итогам аудита

## Цель
Закрыть замечания ревизии: админский каталог с неактивными данными, валидация API, EF-фильтры вместо raw SQL, N+1, дублирование, индексы, тесты, документация и эксплуатационные мелочи.

## Что сделано
- Фильтры и сортировка переписаны на EF Core LINQ (`ProductAttributeFilterRepository`); `TextAttributeValue.Value` и `DecimalAttributeValue.Value` переведены на owned-маппинг, миграция `AttributeValueOwnedMapping` (схема не меняется).
- Добавлены частичные индексы `(attribute_id, value_*)` и `(category_id, is_active)` миграцией `AddAttributeFilterIndexes`.
- `ShowcaseCatalogService` — общий сервис видимости категорий и набора атрибутов для витрины и админки; `includeInactive` для админки.
- `AttributeFilterValidation` проверяет принадлежность атрибута категории, тип, границы, сортировку; ошибки уходят через middleware единым JSON-форматом.
- Новый admin-запрос `GetCatalogProducts`: фильтры/сортировка по всем товарам, включая неактивные; админский каталог открывает неактивные категории.
- Убран N+1: `IProductRepository.GetByIdsAsync` + пакетная загрузка карточек в show case и админском каталоге.
- Добавлены интеграционные тесты на PostgreSQL (Testcontainers, fallback через `SHOPAPI_TEST_CONNECTION`), тесты валидации и админского каталога.
- Булев фильтр оставлен select «любое/Да/Нет»; сортировка сохраняется при «Применить»; README обновлён.
- `Auth:SeedAdmin` перенесён в Development-конфиг (локальный файл не в git), cookie `SecurePolicy` — Always вне Development.

## Решения
- Read-модель фильтров использует EF Core LINQ, без raw SQL; owned-маппинг сохраняет прежние колонки БД.
- При отсутствии внешней тестовой БД интеграционные тесты поднимают `postgres:16` через Testcontainers. В этой песочнице Docker named pipe недоступен, поэтому проверка выполнена через локальный PostgreSQL.

## Осталось
- Нет UI смены пароля/управления пользователями; нет доменных событий (в текущем объёме не требовались).

## Ключевые файлы
- `src/ShopAPI.Application/Showcase/Services/ShowcaseCatalogService.cs`
- `src/ShopAPI.Application/Showcase/Filters/AttributeFilterValidation.cs`
- `src/ShopAPI.Application/Products/Queries/GetCatalogProducts/`
- `src/ShopAPI.Infrastructure/Repositories/ProductAttributeFilterRepository.cs`
- `src/ShopAPI.Infrastructure/Migrations/20261214184312_AddAttributeFilterIndexes.cs`
- `src/ShopAPI.WebAPI/Controllers/CatalogController.cs`
- `src/ShopAPI.WebAPI/Pages/Admin/Catalog/Index.cshtml(.cs)`
- `tests/ShopAPI.Integration.Tests/Persistence/ShowcaseFiltersIntegrationTests.cs`
- `README.md`
