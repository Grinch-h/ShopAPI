# ShopAPI: README с целью, возможностями и полным описанием проекта

## Цель
Переписать README так, чтобы по нему можно было с нуля понять, зачем нужен проект, что он умеет, как его запустить и как он устроен.

## Что сделано
- README переписан целиком: цель, возможности, основные сценарии, стек, требования, структура, быстрый старт, конфигурация, архитектура, правила домена, админка, API, фильтры, демо-данные, миграции, тесты, частые проблемы и ограничения.
- Добавлены актуальные детали: Visual Studio/профиль `http`, сертификат, SDK roll-forward, Testcontainers/`SHOPAPI_TEST_CONNECTION`, owned-маппинг и индексы фильтров.
- Исправлено расхождение: `inStock` в списке товаров витрины теперь учитывает `Tenant:IsQuantityTracked`, как и в карточке товара.

## Проверка
- `dotnet build ShopAPI.slnx` — 0 ошибок, 0 предупреждений.
- Тесты: Domain 103, Application 50, WebAPI 7, Integration 13 — все проходят.
- Интеграционные тесты прогнаны через локальный PostgreSQL fallback (Testcontainers в песочнице упирается в named pipes Docker).

## Ключевые файлы
- `README.md`
- `src/ShopAPI.Application/Showcase/Queries/GetShowcaseProducts/GetShowcaseProductsHandler.cs`
- `tests/ShopAPI.Application.Tests/Showcase/`
- `tests/ShopAPI.Integration.Tests/Persistence/ShowcaseFiltersIntegrationTests.cs`
