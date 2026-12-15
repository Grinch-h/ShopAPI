# ShopAPI: фильтры по атрибутам и расширение демо-данных

## Цель
Дать фильтрацию товаров по атрибутам категории (числа с диапазоном, булевы, строковые из списка) и сортировку по числовым, в UI админского каталога и в API витрины.

## Что сделано
- `AttributeFilter`, `AttributeSort`, `AttributeFilterDescriptor` в `Application/Showcase/Filters`.
- `IProductAttributeFilterRepository` + SQL-реализация: фильтр по значениям атрибутов, сортировка по числовому атрибуту, сбор данных для UI (значения строк, min/max, true/false).
- `GetShowcaseProductsQuery` принимает фильтры и сортировку; `GET /api/catalog/{id}/products` парсит `attr.{id}.min/.max/.bool`, `attr.{id}`, `sortBy/sortDir`.
- `GET /api/catalog/{id}/filters` — описание доступных значений фильтра.
- UI каталога: панель фильтров с выпадающими списками (строковые), диапазонами от/до (числовые), выбором Да/Нет (булевы) и кнопками сортировки активных числовых атрибутов.
- Демо-сид: 6 товаров в категории «iPhone 16 Pro» (было 1) + 2 в Samsung, всего 14 товаров.
- Тесты Application: +3 теста на фильтрацию и сортировку.

## Решения
- Фильтры в админском каталоге работают через витринные запросы (только активные товары/атрибуты), без фильтров показывается обычный список админки.
- Query-параметры UI не содержат точек (`f_{id}_min`), потому что Razor Pages не связывает `dict.attr.3.min`.

## Осталось
- Сортировки по цене/названию нет (только по числовым атрибутам).
- Булевы фильтры показывают только значения, реально присутствующие у активных товаров.

## Ключевые файлы
- `src/ShopAPI.Application/Showcase/Filters/`
- `src/ShopAPI.Application/Abstractions/IProductAttributeFilterRepository.cs`
- `src/ShopAPI.Infrastructure/Repositories/ProductAttributeFilterRepository.cs`
- `src/ShopAPI.WebAPI/Controllers/CatalogController.cs`
- `src/ShopAPI.WebAPI/Pages/Admin/Catalog/Index.cshtml(.cs)`
- `src/ShopAPI.WebAPI/Seed/DemoDataSeeder.cs`
