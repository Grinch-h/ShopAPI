# ShopAPI: API витрины

## Цель
Добавить публичный API витрины поверх готового Application-слоя: активные категории, товары и карточка товара, скрывая всё неактивное.

## Что сделано
- Запросы `Showcase/Queries`: `GetActiveCatalog`, `GetShowcaseProducts`, `GetShowcaseProductById` с отдельными DTO.
- Контроллер `CatalogController`: `GET /api/catalog`, `GET /api/catalog/{id}/products`, `GET /api/products/{id}`.
- В `IProductRepository`/`ProductRepository` добавлен `GetPagedByCategoryIdsAsync` (фильтр `isActive`, `AsNoTracking`).
- Тесты Application +12 (фильтрация неактивных категорий/товаров/атрибутов, поддерево, 404, режим витрины).
- README дополнен разделом API.

## Решения
- Видимость категории — активна она и вся цепочка предков; товара — активен товар и его категория.
- Поддерево категорий обходится в памяти по `ParentCategoryId` (не полагаемся на EF-трансляцию `parent_path.Contains`).
- `inStock` = `IsQuantityTracked && quantity > 0`, цена скрывается при `IsShowcase`.
- Списки товаров пагинируются в репозитории, а не в памяти.

## Осталось
- Поиск/фильтры по атрибутам, `GET /api/categories/{id}`, атрибуты категорий в API витрины не добавлялись (вне согласованного объёма).
- Демо-БД пришлось пересоздать: после первого сида флаг `is_active=false` у iPad не сохранился в БД (повторный сид создал корректные данные).

## Ключевые файлы
- `src/ShopAPI.Application/Showcase/`
- `src/ShopAPI.WebAPI/Controllers/CatalogController.cs`
- `src/ShopAPI.Infrastructure/Repositories/ProductRepository.cs`
- `tests/ShopAPI.Application.Tests/Showcase/`
