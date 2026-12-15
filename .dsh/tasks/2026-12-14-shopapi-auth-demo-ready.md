# ShopAPI: стабильный запуск, аутентификация, RowVersion, тесты, демо-данные

## Цель
Убрать CryptographicException, добавить вход в админку, закрыть конкурентность для атрибутов/картинок, покрыть приложение тестами и наполнить базу наглядным демо-набором.

## Что сделано
- Data Protection: ключи перенесены в `src/ShopAPI.WebAPI/.data-protection-keys` (+ `.gitignore`), формы и cookie переживают перезапуск.
- Аутентификация: `AdminUser` в БД, PBKDF2-хеш, миграция `AddAdminUsers`, cookie-вход, страница `/Admin/Login`, выход, защита всего `/Admin` кроме входа.
- RowVersion добавлен в команды значений атрибутов и всех операций с изображениями, токен прокинут в формы, конфликт даёт 409.
- Тесты: 144 шт. (Domain 103, Application 22, WebAPI 7, Integration 12); `dotnet test` в песочнице упирается в named pipes — exe-проекты запускаются напрямую.
- Демо-данные: 18 категорий (4 уровня), 9 атрибутов трёх типов, 8 товаров, 12 изображений в MinIO; сид `--seed-demo` идемпотентен.
- Добавлены `README.md` и `appsettings.Development.example.json`.

## Решения
- Пароль администратора: `admin / Admin123!` из `Auth:SeedAdmin`, создаётся только при пустой таблице пользователей.
- Удаление файла дополнительного изображения перенесено после успешного сохранения, чтобы конфликт RowVersion не оставлял битую ссылку.
- Демо-сид идёт через MediatR-команды, то есть реально проверяет доменные правила.

## Осталось / ограничения
- Смены пароля и управления пользователями в UI пока нет; `dotnet test` требует среды без запрета named pipes; Swagger/controllers-заглушки не убирались.

## Ключевые файлы
- `src/ShopAPI.WebAPI/Program.cs`
- `src/ShopAPI.WebAPI/Seed/DemoDataSeeder.cs`
- `src/ShopAPI.WebAPI/Seed/StartupSeeder.cs`
- `src/ShopAPI.WebAPI/Pages/Admin/Login.cshtml(.cs)`
- `src/ShopAPI.Domain/Users/AdminUser.cs`
- `src/ShopAPI.Infrastructure/Services/Pbkdf2PasswordHasher.cs`
- `src/ShopAPI.Application/Auth/Commands/LoginAdmin/`
- `src/ShopAPI.WebAPI/Pages/Admin/Products/Images.cshtml(.cs)`
- `src/ShopAPI.WebAPI/Pages/Admin/Products/AttributeValues.cshtml(.cs)`
- `tests/ShopAPI.Domain.Tests/`, `tests/ShopAPI.Application.Tests/`, `tests/ShopAPI.WebAPI.Tests/`
