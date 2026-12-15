# ShopAPI: устранение ошибки сертификата при запуске из Visual Studio

## Цель
Убрать окно «Сбой добавления сертификата в хранилище доверенных корневых сертификатов» при запуске проекта из Visual Studio и восстановить сборку после смены SDK.

## Что сделано
- Причина окна: `ShopAPI.WebAPI.csproj.user` содержал `ActiveDebugProfile = https`; Visual Studio пыталась доверять HTTPS-сертификату. Сам сертификат ASP.NET Core валиден и доверен (проверено `dotnet dev-certs https --check --trust`).
- В `src/ShopAPI.WebAPI/ShopAPI.WebAPI.csproj.user` профиль переключён на `http`; профиль `https` в `launchSettings.json` оставлен для ручного выбора.
- `global.json`: добавлен `rollForward: major` — при отсутствии SDK 10.0.401 используется установленный 11.0.101, но при наличии 10.0.401 он остаётся приоритетным.

## Проверка
- `dotnet --version` → 11.0.101; `dotnet build ShopAPI.slnx` — 0 ошибок, 0 предупреждений.
- Все тесты проходят: Domain 103, Application 50, WebAPI 7, Integration 13 (интеграционные — через локальный PostgreSQL fallback).
- Запуск с профилем `http` на порту 5055: `/Admin/Login` → 200, `/Admin/Home/Index` без входа → редирект на логин.

## Осталось
- Перезапустить Visual Studio, чтобы она перечитала `.csproj.user` (файл локальный и не входит в git).
- Если понадобится запускать именно HTTPS-профиль, отдельно разобрать доверие сертификата в Visual Studio.

## Ключевые файлы
- `src/ShopAPI.WebAPI/ShopAPI.WebAPI.csproj.user`
- `global.json`
