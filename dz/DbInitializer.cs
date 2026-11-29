namespace dz;

public static class DbInitializer
{
    public static void Initialize(ShopDbContext context)
    {
        context.Database.EnsureCreated();

        if (context.Countries.Any())
        {
            return;
        }

        var ukraine = new Country { Name = "Україна" };
        var poland = new Country { Name = "Польща" };
        context.Countries.AddRange(ukraine, poland);
        context.SaveChanges();

        var kyiv = new City { Name = "Київ", Country = ukraine };
        var lviv = new City { Name = "Львів", Country = ukraine };
        var warsaw = new City { Name = "Варшава", Country = poland };
        context.Cities.AddRange(kyiv, lviv, warsaw);
        context.SaveChanges();

        var manager = new Position { Name = "Менеджер магазину" };
        var cashier = new Position { Name = "Касир" };
        var consultant = new Position { Name = "Продавець-консультант" };
        context.Positions.AddRange(manager, cashier, consultant);
        context.SaveChanges();

        var electronics = new Category { Name = "Електроніка" };
        var food = new Category { Name = "Продукти харчування" };
        var accessories = new Category { Name = "Аксесуари" };
        context.Categories.AddRange(electronics, food, accessories);
        context.SaveChanges();

        var p1 = new Product
        {
            Name = "Смартфон Samsung Galaxy S24",
            Price = 34999.00m,
            Discount = 5.0f,
            Category = electronics,
            Quantity = 25,
            IsInStock = true
        };

        var p2 = new Product
        {
            Name = "Ноутбук ASUS ZenBook 14",
            Price = 42500.00m,
            Discount = 0.0f,
            Category = electronics,
            Quantity = 10,
            IsInStock = true
        };

        var p3 = new Product
        {
            Name = "Кава в зернах Lavazza Qualita Oro 1 кг",
            Price = 649.50m,
            Discount = 10.0f,
            Category = food,
            Quantity = 80,
            IsInStock = true
        };

        var p4 = new Product
        {
            Name = "Чохол для смартфона",
            Price = 399.00m,
            Discount = 15.0f,
            Category = accessories,
            Quantity = 150,
            IsInStock = true
        };

        var p5 = new Product
        {
            Name = "Універсальний кабель USB-C",
            Price = 250.00m,
            Discount = 0.0f,
            Category = accessories,
            Quantity = 0,
            IsInStock = false
        };

        context.Products.AddRange(p1, p2, p3, p4, p5);
        context.SaveChanges();

        var shop1 = new Shop
        {
            Name = "Гіпермаркет 'Центральний'",
            Address = "вул. Хрещатик, 24",
            City = kyiv,
            ParkingArea = 120,
            Products = new List<Product> { p1, p2, p3, p4 }
        };

        var shop2 = new Shop
        {
            Name = "Супермаркет 'Галицький'",
            Address = "просп. Свободи, 15",
            City = lviv,
            ParkingArea = 50,
            Products = new List<Product> { p3, p4, p5 }
        };

        var shop3 = new Shop
        {
            Name = "TechStore Warsaw",
            Address = "Marszalkowska 104",
            City = warsaw,
            ParkingArea = 80,
            Products = new List<Product> { p1, p2, p4 }
        };

        context.Shops.AddRange(shop1, shop2, shop3);
        context.SaveChanges();

        var w1 = new Worker
        {
            Name = "Олександр",
            Surname = "Мельник",
            Salary = 32000.00m,
            Email = "o.melnyk@shop.ua",
            PhoneNumber = "+380501234567",
            Position = manager,
            Shop = shop1
        };

        var w2 = new Worker
        {
            Name = "Олена",
            Surname = "Ткаченко",
            Salary = 18500.00m,
            Email = "o.tkachenko@shop.ua",
            PhoneNumber = "+380679876543",
            Position = cashier,
            Shop = shop1
        };

        var w3 = new Worker
        {
            Name = "Ігор",
            Surname = "Кравченко",
            Salary = 21000.00m,
            Email = "i.kravchenko@shop.ua",
            PhoneNumber = "+380931122334",
            Position = consultant,
            Shop = shop2
        };

        var w4 = new Worker
        {
            Name = "Piotr",
            Surname = "Nowak",
            Salary = 5200.00m,
            Email = "p.nowak@techstore.pl",
            PhoneNumber = "+48221234567",
            Position = manager,
            Shop = shop3
        };

        context.Workers.AddRange(w1, w2, w3, w4);
        context.SaveChanges();
    }
}
