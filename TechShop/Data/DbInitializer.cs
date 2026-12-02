using TechShop.Models;

namespace TechShop.Data
{
    public static class DbInitializer
    {
        public static void Initialize(AppDbContext context)
        {
            if (context.Products.Any()) return;

            var categories = new Category[]
            {
                new Category { Name = "Смартфоны" },
                new Category { Name = "Ноутбуки" },
                new Category { Name = "Планшеты" },
                new Category { Name = "Наушники" },
                new Category { Name = "Бытовая техника" },
                new Category { Name = "Аксессуары" }
            };
            context.Categories.AddRange(categories);
            context.SaveChanges();

            var products = new List<Product>
            {
                // iPhone
                new Product
                {
                    Name = "Apple iPhone 15 Pro Max",
                    Description = "Титановый корпус, чип A17 Pro, камера 48 Мп. Флагман от Apple.",
                    CategoryId = categories[0].Id,
                    Variants = new List<ProductVariant>
                    {
                        new ProductVariant { Color = "Черный", Memory = "128 ГБ", Price = 750000, ImageUrl = "/images/products/iphone15_black.png", StockQuantity = 5 },
                        new ProductVariant { Color = "Черный", Memory = "256 ГБ", Price = 800000, ImageUrl = "/images/products/iphone15_black.png", StockQuantity = 3 },
                        new ProductVariant { Color = "Белый", Memory = "256 ГБ", Price = 810000, ImageUrl = "/images/products/iphone15_white.png", StockQuantity = 2 }
                    }
                },
                // Samsung
                new Product
                {
                    Name = "Samsung Galaxy S24 Ultra",
                    Description = "Экран 6.8 дюймов, камера 200 Мп, встроенный стилус S Pen.",
                    CategoryId = categories[0].Id,
                    Variants = new List<ProductVariant>
                    {
                        new ProductVariant { Color = "Серый", Memory = "12/256 ГБ", Price = 680000, ImageUrl = "/images/products/samsung_s24.png", StockQuantity = 10 },
                        new ProductVariant { Color = "Серый", Memory = "12/512 ГБ", Price = 750000, ImageUrl = "/images/products/samsung_s24.png", StockQuantity = 4 }
                    }
                },
                // MacBook
                new Product
                {
                    Name = "Apple MacBook Air M3",
                    Description = "Тонкий, легкий, до 18 часов работы без зарядки.",
                    CategoryId = categories[1].Id,
                    Variants = new List<ProductVariant>
                    {
                        // У ноутбука нет цвета/памяти, просто одна вариация
                        new ProductVariant { Color = null, Memory = null, Price = 620000, ImageUrl = "/images/products/macbook.png", StockQuantity = 7 }
                    }
                }
            };

            context.Products.AddRange(products);
            context.SaveChanges();
        }
    }
}