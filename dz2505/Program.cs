class Program
{
    static void Main()
    {
        Console.WriteLine("=== Демонстрация SOLID принципов ===\n");

        // SRP - Single Responsibility Principle
        Console.WriteLine("--- SRP: Принцип единственной ответственности ---");
        var invoice = new Invoice { Id = 1, Items = new List<string> { "Товар1", "Товар2", "Товар3" } };
        invoice.CalculateTotal(150.0);
        Console.WriteLine($"Инвойс {invoice.Id} на сумму: {invoice.TotalAmount}");

        var repository = new InvoiceRepository();
        repository.SaveToDatabase(invoice);

        var notification = new NotificationService();
        notification.SendEmailNotification(invoice);
        Console.WriteLine();

        // OCP - Open/Closed Principle
        Console.WriteLine("--- OCP: Принцип открытости/закрытости ---");
        double amount = 1000;

        var regularDiscount = new DiscountCalculator(new RegularDiscount());
        Console.WriteLine($"Обычный клиент: скидка {regularDiscount.CalculateDiscount(amount)}");

        var vipDiscount = new DiscountCalculator(new VIPDiscount());
        Console.WriteLine($"VIP клиент: скидка {vipDiscount.CalculateDiscount(amount)}");

        var newYearDiscount = new DiscountCalculator(new NewYearDiscount());
        Console.WriteLine($"Новогодняя скидка: {newYearDiscount.CalculateDiscount(amount)}");

        var studentDiscount = new DiscountCalculator(new StudentDiscount());
        Console.WriteLine($"Студенческая скидка: {studentDiscount.CalculateDiscount(amount)}");
        Console.WriteLine();

        // LSP - Liskov Substitution Principle
        Console.WriteLine("--- LSP: Принцип подстановки Барбары Лисков ---");
        List<Bird> birds = new List<Bird> { new Sparrow(), new Ostrich() };

        foreach (var bird in birds)
        {
            bird.Move();
            if (bird is IFlyingBird flyingBird)
            {
                flyingBird.Fly();
            }
        }
        Console.WriteLine();

        // ISP - Interface Segregation Principle
        Console.WriteLine("--- ISP: Принцип разделения интерфейса ---");
        var basicPrinter = new BasicPrinter();
        basicPrinter.Print();

        var multiPrinter = new MultiFunctionPrinter();
        multiPrinter.Print();
        multiPrinter.Scan();
        multiPrinter.Fax();
        Console.WriteLine();

        // DIP - Dependency Inversion Principle
        Console.WriteLine("--- DIP: Принцип инверсии зависимостей ---");
        var smsManager = new NotificationManager(new SmsService());
        smsManager.Notify("Ваш заказ подтвержден");

        var emailManager = new NotificationManager(new EmailService());
        emailManager.Notify("Ваш заказ отправлен");

        var pushManager = new NotificationManager(new PushNotificationService());
        pushManager.Notify("Ваш заказ доставлен");

        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}