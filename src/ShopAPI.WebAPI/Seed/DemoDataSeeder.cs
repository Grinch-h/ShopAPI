using MediatR;
using ShopAPI.Application.Abstractions;
using ShopAPI.Application.Attributes.Commands.CreateCategoryAttribute;
using ShopAPI.Application.Categories.Commands.CreateCategory;
using ShopAPI.Application.Products.Commands.CreateProductCommand;
using ShopAPI.Application.Products.Dtos;
using ShopAPI.Domain.Interfaces.Repositories;

namespace ShopAPI.WebAPI.Seed;

// Демо-набор для показа: дерево категорий в четыре уровня, атрибуты трёх типов
// на разных уровнях (наследуются вниз), товары в листовых категориях.
// Сид идемпотентный — если категории уже есть, ничего не делает.
public static class DemoDataSeeder
{
    public static async Task SeedAsync(
        IServiceProvider services,
        ILogger logger,
        CancellationToken ct = default)
    {
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;

        var categories = sp.GetRequiredService<ICategoryRepository>();
        if ((await categories.GetAllAsync(ct)).Count > 0)
        {
            logger.LogInformation("Демо-данные уже есть — сид пропущен");
            return;
        }

        var mediator = sp.GetRequiredService<IMediator>();
        var storage = sp.GetRequiredService<IImageStorage>();
        var environment = sp.GetRequiredService<IWebHostEnvironment>();
        var imagesRoot = Path.Combine(environment.WebRootPath, "demo");
        var uploaded = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        async Task<string> ImageKeyAsync(string fileName)
        {
            if (uploaded.TryGetValue(fileName, out var existing))
                return existing;

            var path = Path.Combine(imagesRoot, fileName);
            if (!File.Exists(path))
                throw new FileNotFoundException($"Демо-изображение не найдено: {path}", path);

            await using var stream = File.OpenRead(path);
            var key = await storage.UploadAsync(stream, "image/png", fileName, ct);
            uploaded[fileName] = key;
            return key;
        }

        static AttributeValueInputDto Text(int id, string value)
            => new(id, "Text", value, null, null);

        static AttributeValueInputDto Number(int id, decimal value)
            => new(id, "Decimal", null, value, null);

        static AttributeValueInputDto Flag(int id, bool value)
            => new(id, "Bool", null, null, value);

        logger.LogInformation("Создание демо-атрибутов...");

        var warranty = await mediator.Send(new CreateCategoryAttributeCommand("Гарантия", "Decimal", "мес"), ct);
        var color = await mediator.Send(new CreateCategoryAttributeCommand("Цвет", "Text", null), ct);
        var memory = await mediator.Send(new CreateCategoryAttributeCommand("Объём памяти", "Decimal", "ГБ"), ct);
        var wireless = await mediator.Send(new CreateCategoryAttributeCommand("Беспроводная зарядка", "Bool", null), ct);
        var weight = await mediator.Send(new CreateCategoryAttributeCommand("Вес", "Decimal", "кг"), ct);
        var connection = await mediator.Send(new CreateCategoryAttributeCommand("Тип подключения", "Text", null), ct);
        var power = await mediator.Send(new CreateCategoryAttributeCommand("Мощность", "Decimal", "Вт"), ct);
        var season = await mediator.Send(new CreateCategoryAttributeCommand("Сезон", "Text", null), ct);
        var size = await mediator.Send(new CreateCategoryAttributeCommand("Размер", "Decimal", null), ct);

        logger.LogInformation("Создание дерева категорий...");

        async Task<int> AddCategory(
            string name,
            int? parentId,
            IReadOnlyList<int>? attributeIds = null,
            string? imageKey = null,
            bool isActive = true)
            => await mediator.Send(
                new CreateCategoryCommand(name, imageKey, isActive, parentId, attributeIds), ct);

        // Электроника: Гарантия на корне — наследуется всеми товарами ветки.
        var electronics = await AddCategory("Электроника", null, new[] { warranty }, await ImageKeyAsync("electronics.png"));

        // Смартфоны: Цвет и Объём памяти наследуются только внутри этой ветки.
        var smartphones = await AddCategory("Смартфоны", electronics, new[] { color, memory });

        // Apple: собственный атрибут, которого нет у соседней ветки Samsung.
        var apple = await AddCategory("Apple", smartphones, new[] { wireless });
        var iphoneCategory = await AddCategory("iPhone 16 Pro", apple);
        var ipadCategory = await AddCategory("iPad Air 11", apple);

        var samsung = await AddCategory("Samsung", smartphones);

        // Ноутбуки: Вес свой, наследуют Гарантию от Электроники.
        var laptops = await AddCategory("Ноутбуки", electronics, new[] { weight });
        var macbook = await AddCategory("MacBook", laptops);

        // Наушники: листовая категория со своим атрибутом.
        var headphones = await AddCategory("Наушники", electronics, new[] { connection });

        // Бытовая техника: тот же атрибут Гарантия используется в независимой ветке.
        var appliances = await AddCategory("Бытовая техника", null, new[] { warranty }, await ImageKeyAsync("appliances.png"));
        var kitchen = await AddCategory("Кухня", appliances, new[] { power });
        var coffeeMachines = await AddCategory("Кофемашины", kitchen);
        var cleaning = await AddCategory("Клининг", appliances);
        var robotVacuums = await AddCategory("Роботы-пылесосы", cleaning);

        // Одежда: Сезон на корне, Размер у Обуви; Аксессуары — выключенная пустая категория.
        var clothing = await AddCategory("Одежда", null, new[] { season }, await ImageKeyAsync("clothing.png"));
        var men = await AddCategory("Мужская", clothing);
        var shoes = await AddCategory("Обувь", men, new[] { size });
        await AddCategory("Аксессуары", clothing, isActive: false);

        logger.LogInformation("Создание демо-товаров...");

        async Task<int> AddProduct(
            string name,
            int categoryId,
            decimal price,
            string currency,
            int quantity,
            string description,
            string mainImageFile,
            string[]? additionalImageFiles,
            bool isActive,
            params AttributeValueInputDto[] attributes)
        {
            IReadOnlyList<string>? additionalKeys = null;
            if (additionalImageFiles is not null)
            {
                var keys = new List<string>(additionalImageFiles.Length);
                foreach (var file in additionalImageFiles)
                    keys.Add(await ImageKeyAsync(file));

                additionalKeys = keys;
            }

            return await mediator.Send(new CreateProductCommand(
                name,
                categoryId,
                new MoneyInputDto(price, currency),
                quantity,
                await ImageKeyAsync(mainImageFile),
                additionalKeys,
                description,
                isActive,
                attributes.Length == 0 ? null : attributes), ct);
        }

        await AddProduct(
            "iPhone 16 Pro 256 ГБ",
            iphoneCategory,
            119_990m, "RUB", 12,
            "Флагман Apple с титановым корпусом. Демонстрирует все четыре унаследованных атрибута ветки.",
            "iphone16pro.png", new[] { "iphone16pro-extra.png" }, true,
            Number(warranty, 24), Text(color, "Титан"), Number(memory, 256), Flag(wireless, true));

        // Ещё товары той же листовой категории — чтобы на витрине было что фильтровать
        // и сортировать по числовым атрибутам (цена, объём памяти, гарантия).
        await AddProduct(
            "iPhone 16 Pro 128 ГБ",
            iphoneCategory,
            109_990m, "RUB", 5,
            "Младшая конфигурация iPhone 16 Pro.",
            "iphone16pro.png", null, true,
            Number(warranty, 24), Text(color, "Чёрный"), Number(memory, 128), Flag(wireless, true));

        await AddProduct(
            "iPhone 16 Pro Max 256 ГБ",
            iphoneCategory,
            139_990m, "RUB", 9,
            "Старшая модель с большим экраном.",
            "iphone16pro.png", null, true,
            Number(warranty, 24), Text(color, "Титан"), Number(memory, 256), Flag(wireless, true));

        await AddProduct(
            "iPhone 16 Pro Max 512 ГБ",
            iphoneCategory,
            159_990m, "RUB", 3,
            "Максимальный объём памяти в линейке.",
            "iphone16pro.png", null, true,
            Number(warranty, 24), Text(color, "Чёрный"), Number(memory, 512), Flag(wireless, true));

        await AddProduct(
            "iPhone 16 Pro 256 ГБ (дубль гарантии)",
            iphoneCategory,
            115_000m, "RUB", 2,
            "Базовый 256 ГБ с гарантией 12 месяцев.",
            "iphone16pro.png", null, true,
            Number(warranty, 12), Text(color, "Синий"), Number(memory, 256), Flag(wireless, false));

        await AddProduct(
            "iPhone 16 Pro 1 ТБ",
            iphoneCategory,
            179_990m, "RUB", 1,
            "Топовая конфигурация на 1 ТБ.",
            "iphone16pro.png", null, true,
            Number(warranty, 24), Text(color, "Чёрный"), Number(memory, 1024), Flag(wireless, true));

        await AddProduct(
            "iPad Air 11 128 ГБ",
            ipadCategory,
            59_990m, "RUB", 8,
            "Планшет Apple. Выключен, чтобы показать неактивный товар в списке.",
            "ipadair.png", null, false,
            Number(warranty, 24), Text(color, "Серый"), Number(memory, 128), Flag(wireless, false));

        await AddProduct(
            "Galaxy S25 256 ГБ",
            samsung,
            89_990m, "RUB", 15,
            "Флагман Samsung. Наследует атрибуты Смартфонов, но не атрибут соседней ветки Apple.",
            "galaxys25.png", null, true,
            Number(warranty, 24), Text(color, "Чёрный"), Number(memory, 256));

        await AddProduct(
            "Galaxy S25 Ultra 512 ГБ",
            samsung,
            109_990m, "RUB", 4,
            "Старшая модель Samsung.",
            "galaxys25.png", null, true,
            Number(warranty, 24), Text(color, "Серебристый"), Number(memory, 512));

        await AddProduct(
            "MacBook Air 13 M3",
            macbook,
            1_499m, "USD", 7,
            "Ноутбук Apple. Цена в USD, атрибуты — Гарантия и Вес.",
            "macbookair.png", null, true,
            Number(warranty, 24), Number(weight, 1.24m));

        await AddProduct(
            "AirPods Pro 2",
            headphones,
            21_990m, "RUB", 20,
            "Наушники. Своя ветка атрибутов: Гарантия и Тип подключения.",
            "airpods.png", null, true,
            Number(warranty, 12), Text(connection, "Bluetooth"));

        await AddProduct(
            "Кофемашина DeLonghi Magnifica",
            coffeeMachines,
            54_990m, "RUB", 6,
            "Кухонная техника. Наследует Гарантию и Мощность.",
            "coffee.png", null, true,
            Number(warranty, 24), Number(power, 1450m));

        await AddProduct(
            "Робот-пылесос Xiaomi S20",
            robotVacuums,
            29_990m, "RUB", 10,
            "Клининговая техника. Наследует только Гарантию с корня ветки.",
            "robotvacuum.png", null, true,
            Number(warranty, 24));

        await AddProduct(
            "Кроссовки New Balance 574",
            shoes,
            12_990m, "RUB", 9,
            "Обувь. Сезон и Размер — атрибуты разных уровней дерева.",
            "sneakers.png", null, true,
            Text(season, "Всесезон"), Number(size, 42));

        logger.LogInformation(
            "Демо-данные созданы: категорий — {Categories}, атрибутов — 9, товаров — 14, изображений — {Images}",
            (await categories.GetAllAsync(ct)).Count,
            uploaded.Count);
    }
}
