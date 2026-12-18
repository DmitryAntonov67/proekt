while (true)
{
    Console.WriteLine("\n РЫБОЛОВНЫЙ МАГАЗИН ");
    Console.WriteLine("1. Спиннинговая ловля");
    Console.WriteLine("2. Поплавочная ловля");
    Console.WriteLine("3. Карповая ловля");
    Console.WriteLine("4. Фидерная ловля");
    Console.WriteLine("0. Выход");
    Console.Write("Выберите вид ловли: ");
    int choice = Convert.ToInt32(Console.ReadLine());

    if (choice == 0)
    {
        Console.WriteLine("Приходите еще)");
        break;
    }

    switch (choice)
    {
        case 1:
            ShowSpinning();
            break;
        case 2:
            ShowFloat();
            break;
        case 3:
            ShowCarp();
            break;
        case 4:
            ShowFeeder();
            break;
        default:
            Console.WriteLine("Неверный выбор.");
            break;
    }
}

void ShowSpinning()
{
    while (true)
    {
        Console.WriteLine("\n СПИННИНГ ");
        Console.WriteLine("1. Бюджетная сборка");
        Console.WriteLine("2. Средняя сборка");
        Console.WriteLine("3. Премиум сборка");
        Console.WriteLine("0. Назад");
        Console.Write("Выберите бюджет: ");
        int b = Convert.ToInt32(Console.ReadLine());

        if (b == 0)
        {
            return;
        }

        List<string> items = new List<string>();

        switch (b)
        {
            case 1:
                items.Add("Удилище: Думчев 2.1м (5-25г)");
                items.Add("Катушка: Shaman Aero XR 2000");
                items.Add("Шнур: Matrix 0.14");
                items.Add("Приманки: вертушки, виброхвосты");
                break;
            case 2:
                items.Add("Удилище: Maximus Workman 2.4м");
                items.Add("Катушка: Daiwa Crossfire 2500");
                items.Add("Шнур: Sunline PE 0.16");
                items.Add("Приманки: воблеры, джиг");
                break;
            case 3:
                items.Add("Удилище: G.Loomis NRX 2.4м");
                items.Add("Катушка: Shimano Stella 2500");
                items.Add("Шнур: YGK G-Soul 0.16");
                items.Add("Приманки: OSP, Megabass");
                break;
            default:
                Console.WriteLine("Неверный бюджет.");
                continue;
        }

        foreach (string item in items)
        {
            Console.WriteLine(item);
        }
    }
}

void ShowFloat()
{
    while (true)
    {
        Console.WriteLine("\n ПОПЛАВОК ");
        Console.WriteLine("1. Бюджетная");
        Console.WriteLine("2. Средняя");
        Console.WriteLine("3. Премиум");
        Console.WriteLine("0. Назад");
        Console.Write("Выберите бюджет: ");
        int b = Convert.ToInt32(Console.ReadLine());

        if (b == 0)
        {
            return;
        }

        List<string> items = new List<string>();

        switch (b)
        {
            case 1:
                items.Add("Удилище: Волжанка 5м");
                items.Add("Катушка: 1000");
                items.Add("Леска: 0.16");
                items.Add("Поплавок: гусиное перо");
                break;
            case 2:
                items.Add("Удилище: Milo 6м");
                items.Add("Катушка: Daiwa Sweepfire 1500");
                items.Add("Леска: Matrix 0.14");
                items.Add("Поплавок: карбоновый");
                break;
            case 3:
                items.Add("Удилище: Colmic 7м");
                items.Add("Катушка: Shimano Ultegra 2000");
                items.Add("Леска: Tubertini 0.12");
                items.Add("Поплавок: ручной сборки");
                break;
            default:
                Console.WriteLine("Неверный бюджет.");
                continue;
        }

        foreach (string item in items)
        {
            Console.WriteLine(item);
        }
    }
}

void ShowCarp()
{
    while (true)
    {
        Console.WriteLine("\n КАРПОВАЯ ЛОВЛЯ ");
        Console.WriteLine("1. Бюджетная");
        Console.WriteLine("2. Средняя");
        Console.WriteLine("3. Премиум");
        Console.WriteLine("0. Назад");
        Console.Write("Выберите бюджет: ");
        int b = Convert.ToInt32(Console.ReadLine());

        if (b == 0)
        {
            return;
        }

        List<string> items = new List<string>();

        switch (b)
        {
            case 1:
                items.Add("Удилище: Carp Expert 3.6м");
                items.Add("Катушка: Carp Expert 5000");
                items.Add("Леска: 0.25");
                items.Add("Оснастка: пружина, бойлы");
                break;
            case 2:
                items.Add("Удилище: Shimano Alivio 3.9м");
                items.Add("Катушка: Daiwa Regal 4000");
                items.Add("Леска: Matrix 0.23");
                items.Add("Оснастка: волосяная, бойлы Richworth");
                break;
            case 3:
                items.Add("Удилище: Century FBS 3.9м");
                items.Add("Катушка: Shimano Ultegra 5500");
                items.Add("Леска: Gardner 0.28");
                items.Add("Оснастка: поводки, бойлы Mainline");
                break;
            default:
                Console.WriteLine("Неверный бюджет.");
                continue;
        }

        foreach (string item in items)
        {
            Console.WriteLine(item);
        }
    }
}

void ShowFeeder()
{
    while (true)
    {
        Console.WriteLine("\n ФИДЕР ");
        Console.WriteLine("1. Бюджетная");
        Console.WriteLine("2. Средняя");
        Console.WriteLine("3. Премиум");
        Console.WriteLine("0. Назад");
        Console.Write("Выберите бюджет: ");
        int b = Convert.ToInt32(Console.ReadLine());

        if (b == 0)
        {
            return;
        }

        List<string> items = new List<string>();

        switch (b)
        {
            case 1:
                items.Add("Удилище: Думчев 3.3м (пикер)");
                items.Add("Катушка: Shaman Aero XR 4000");
                items.Add("Леска: Matrix 0.14");
                items.Add("Кормушки: 40г, 60г, Дунаев");
                break;
            case 2:
                items.Add("Удилище: Думчев 3.9м");
                items.Add("Катушка: Shaman Aero XR 5000");
                items.Add("Леска: Matrix 0.16");
                items.Add("Кормушки: метод, Dunaev Black");
                break;
            case 3:
                items.Add("Удилище: Preston Supera X 3.9м");
                items.Add("Катушка: Daiwa TDR 4012 QD");
                items.Add("Леска: Preston 0.14");
                items.Add("Кормушки: Guru, Sonubaits");
                break;
            default:
                Console.WriteLine("Неверный бюджет.");
                continue;
        }

        foreach (string item in items)
        {
            Console.WriteLine(item);
        }
    }
}