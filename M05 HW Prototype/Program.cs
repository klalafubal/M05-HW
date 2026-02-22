public class Product : ICloneable
{
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }

    public Product(string name, decimal price, int quantity)
    {
        Name = name;
        Price = price;
        Quantity = quantity;
    }

    public object Clone()
    {
        return this.MemberwiseClone(); //поверхностное копирование
    }

    public override string ToString() => $"{Name} ({Quantity}шт) - {Price * Quantity} шекелей.";
}

public class Discount : ICloneable
{
    public string Description { get; set; }
    public decimal Amount { get; set; }

    public Discount(string description, decimal amount)
    {
        Description = description;
        Amount = amount;
    }

    public object Clone()
    {
        return this.MemberwiseClone();
    }
}

public class Order : ICloneable
{
    public List<Product> Products { get; set; }
    public List<Discount> Discounts { get; set; }
    public decimal DeliveryFee { get; set; }
    public string PaymentMethod { get; set; }
    public string CustomerName { get; set; }

    public Order()
    {
        Products = new List<Product>();
        Discounts = new List<Discount>();
    }

    //глубокое клонирование
    public object Clone()
    {
        //создаем поверхностную копию заказа
        Order clonedOrder = (Order)this.MemberwiseClone();

        //вручную клонируем список товаров
        clonedOrder.Products = this.Products
            .Select(p => (Product)p.Clone())
            .ToList();

        clonedOrder.Discounts = this.Discounts
            .Select(d => (Discount)d.Clone())
            .ToList();

        return clonedOrder;
    }

    public void ShowOrderInfo()
    {
        Console.WriteLine($"Заказ для: {CustomerName}");
        Console.WriteLine($"Метод оплаты: {PaymentMethod}");
        Console.WriteLine($"Доставка: {DeliveryFee} руб.");
        Console.WriteLine("Товары:");
        foreach (var p in Products) Console.WriteLine($"- {p}");

        decimal totalDiscount = Discounts.Sum(d => d.Amount);
        decimal totalPrice = Products.Sum(p => p.Price * p.Quantity) + DeliveryFee - totalDiscount;

        Console.WriteLine($"Итоговая стоимость (со скидками): {totalPrice} руб.");
        Console.WriteLine(new string('-', 30));
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Демонстрация паттерна Прототип ===\n");

        Order templateOrder = new Order
        {
            CustomerName = "Шаблон",
            DeliveryFee = 500,
            PaymentMethod = "Карта",
            Products = new List<Product>
            {
                new Product("палка", 50000, 1)
            },
            Discounts = new List<Discount>
            {
                new Discount("Промокод на первый заказ", 1000)
            }
        };

        Console.WriteLine("--- Оригинальный шаблон ---");
        templateOrder.ShowOrderInfo();

        Order ivanOrder = (Order)templateOrder.Clone();
        ivanOrder.CustomerName = "кернил хумаров";
        ivanOrder.Products[0].Quantity = 2;
        ivanOrder.Products.Add(new Product("килограмм урана", 1500, 1)); 

        Order annaOrder = (Order)templateOrder.Clone();
        annaOrder.CustomerName = "Мацураев";
        annaOrder.PaymentMethod = "Наличные";
        annaOrder.Discounts.Clear();

        Console.WriteLine("--- Заказ 1 (измененный клон) ---");
        ivanOrder.ShowOrderInfo();

        Console.WriteLine("--- Заказ 2 (измененный клон) ---");
        annaOrder.ShowOrderInfo();

        Console.WriteLine("--- Проверка оригинала ---");
        templateOrder.ShowOrderInfo();

        Console.ReadKey();
    }
}