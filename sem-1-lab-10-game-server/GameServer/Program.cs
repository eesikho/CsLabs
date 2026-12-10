using System.Diagnostics;
namespace GameServer;

public class Program
{
    public static void Main()
    {
        Server server = new Server();
        LoadPlayers(server, "..//..//..//players.csv");
        //
        // var listTimer = Stopwatch.StartNew();
        // for (int i = 0; i < 100_000_000; i++)
        // {
        //     server.FindPlayer("OldMiner");
        // }
        // listTimer.Stop();
        // Console.WriteLine($"Скорость: {listTimer.Elapsed.TotalMilliseconds} мс");
        
        // Сравнение времени поиска по списку и словарю.
        // Поиск четвертого игрока по списку ("OldMiner").
        // Число поисков     Словарь        Список
        // 10_000            0,3754 мс      1,0337 мс
        // 100_000           3,0871 мс      5,9948 мс
        // 10_000_000        345,0689 мс    539,2127 мс
        // 100_000_000       1904,9051 мс   4805,745 мс
        // Во всех замерах словарь оказался быстрее (исключение: если игрок находится
        // близко к началу списка, здесь список работает быстрее). Список проверяет
        // логигы по очереди, а словарь ищет по ключу, Поэтому для списка важно,
        // насколько далеко находится элемент относительно начала списка
        
        while (true)
        {
            PrintMenu();
        
            string choice = Console.ReadLine();
            Console.Clear();
            try
            {
                switch (choice)
                {
                    case "1":
                    {
                        ConnectNewPlayerMenu(server);
                        break;
                    }
                    case "2":
                    {
                        SetOnline(server);
                        break;
                    }
                    
                    case "3":
                    {
                        DisplayListPlayers(server.GetListPlayers());
                        break;
                    }
        
                    case "4":
                    {
                        FindPlayerMenu(server);
                        break;
                    }
        
                    case "5":
                    {
                        ChangeStatsMenu(server);
                        break;
                    }
                        
                    case "0":
                    {
                        return;
                    }
                    default:
                        Console.Clear();
                        Console.WriteLine("Неизвестная команда");
                        break;
                }
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
            Console.WriteLine();
            Console.Write("Нажмите любую клавишу, чтобы выйти...");
            Console.ReadKey(true);
        }
    }

    private static void ConnectNewPlayerMenu(Server server)
    {
        Console.Write("Логин: ");
        string login = Console.ReadLine();

        if (TryReadNumber("Уровень: ", out int level))
        {
            if (TryReadNumber("Здоровье: ", out int health))
            {
                Player player = server.ConnectNewPlayer(login, level, health);
                Console.WriteLine($"«{player.Login}» подключён");
            }
        }
    }

    private static void SetOnline(Server server)
    {
        Console.Write("Логин: ");
        string login = Console.ReadLine();
        server.FindPlayer(login);
        Console.WriteLine("1. Подключить");
        Console.WriteLine("2. Отключить");
        Console.Write("Выберите действие: ");
        string choice = Console.ReadLine();
        if (choice == "1")
        {
            server.ConnectPlayer(login);
        }
        else if (choice == "2")
        {
            server.DisconnectPlayer(login);
        }
        else
        {
            Console.WriteLine("Неизвестная команда");
        }
    }
    private static void DisplayListPlayers(Player[] players)
    {
        foreach (Player player in players)
        {
            string status = player.IsOnline ? "онлайн" : "офлайн";
            Console.WriteLine($"{player.Login} | Уровень: {player.Level} | Здоровье: {player.Health} | {status}");
        }
    }

    private static void FindPlayerMenu(Server server)
    {
        Console.Write("Логин: ");
        string login = Console.ReadLine();
        Player player = server.FindPlayer(login);
        string status = player.IsOnline ? "онлайн" : "офлайн";
        Console.WriteLine($"{player.Login} | Уровень: {player.Level} | Здоровье: {player.Health} | {status}");
    }

    private static void ChangeStatsMenu(Server server)
    {
        Console.Write("Логин: ");
        string login = Console.ReadLine();
        Player player = server.FindPlayer(login);
        if (TryReadNumber("Новое значения уровеня: ", out int level))
        {
            if (TryReadNumber("Новое значения здоровье: ", out int health))
            {
                server.ChangeStats(login, level, health);
            }
        }
    }
    private static List<Player> LoadPlayers(Server server, string filePath)
    {
        List<Player> players = new List<Player>();
        foreach (string line in File.ReadAllLines(filePath))
        {
            string[] infoPlayer = line.Split('|');
            
            string login = infoPlayer[0];
            int level = int.Parse(infoPlayer[1]);
            int health = int.Parse(infoPlayer[2]);
            bool isOnline = bool.Parse(infoPlayer[3]);
            
            server.AddPlayer(new Player(login, level, health, isOnline));
        }
        
        return players;
    }
    
    private static bool TryReadNumber(string text, out int value)
    {
        Console.Write(text);

        if (int.TryParse(Console.ReadLine(), out value))
        {
            return true;
        }
        
        Console.WriteLine("Введите целое число!");
        return false;
    }

    private static void PrintMenu()
    {
        Console.Clear();
        Console.WriteLine("1. Подключить нового игрока");
        Console.WriteLine("2. Подключить/отключить игрока");
        Console.WriteLine("3. Вывод списка всех игроков");
        Console.WriteLine("4. Найти игрока и показать данные");
        Console.WriteLine("5. Изменение характеристик игрока");
        Console.WriteLine("0. Выйти");
        Console.WriteLine();
        Console.Write("Выберите действие: ");
    }
}