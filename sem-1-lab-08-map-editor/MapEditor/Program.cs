namespace MapEditor;

class Program
{
    public static void Main()
    {
        Map map = Map.LoadMap("..//..//..//map.txt");
        Map? snapshot = null;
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
                        map = CreateMapMenu(map);
                        break;
                    }
                    case "2":
                    {
                        ChangeCellMenu(map);
                        break;
                    }
                    case "3":
                    {
                        DisplayMap(map);
                        break;
                    }
                    case "4":
                    {
                        PlacePlayer(map);
                        break;
                    }
                    case "5":
                    {
                        MovePlayerMenu(map);
                        break;
                    }
                    case "6":
                    {
                        snapshot = CreateSnapshotMenu(map);
                        break;
                    }
                    case "7":
                    {
                        RestoreMenu(snapshot, map);
                        break;
                    }
                    case "0":
                        return;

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

    private static void PrintMenu()
    {
        Console.Clear();
        Console.WriteLine("1. Создать новую карту");
        Console.WriteLine("2. Изменить тип клетки");
        Console.WriteLine("3. Показать карту");
        Console.WriteLine("4. Разместить игрока на карте");
        Console.WriteLine("5. Переместить игрока на карте");
        Console.WriteLine("6. Сохранить карту");
        Console.WriteLine("7. Восстановить карту");
        Console.WriteLine("0. Выйти");
        Console.WriteLine();
        Console.Write("Выберите действие: ");
    }
    
    private static void DisplayMap(Map map)
    {
        for (int h = 0; h < map.Height; h++)
        {
            for (int w = 0; w < map.Width; w++)
            {
                if (map.Player != null && map.Player.Value.Position.X == w && map.Player.Value.Position.Y == h)
                {
                    Console.Write('P');
                }
                else
                {
                    Console.Write(map.Cells[h, w].Symbol);
                }
            }
            Console.WriteLine();
        }
    }

    private static void ChangeCellMenu(Map map)
    {
        if (TryReadNumber("Введите X: ", out int x))
        {
            if (TryReadNumber("Введите Y: ", out int y))
            {
                Console.Write("Введите символ ('.', '#', 'W', '^'): ");
                
                if (char.TryParse(Console.ReadLine(), out char symbol))
                {
                    Position position = new Position();
                    position.X = x;
                    position.Y = y;

                    map.ChangeCell(position, symbol);
                }
                else
                {
                    Console.WriteLine("Введите ровно один символ.");
                }
            }
        }
    }

    private static Map CreateMapMenu(Map map)
    {
        if (TryReadNumber("Введите ширину: ", out int width))
        {
            if (TryReadNumber("Введите высоту: ", out int height))
            {
                Map newMap = Map.CreateMap(width, height);
                DisplayMap(newMap);
                return  newMap;
            }
        }
        
        return map;
    }

    private static void PlacePlayer(Map map)
    {
        if (TryReadNumber("Введите X: ", out int x))
        {
            if (TryReadNumber("Введите Y: ", out int y))
            {
                Position position = new Position();
                position.X = x;
                position.Y = y;
                
                map.PlacePlayer(position);
                Console.Clear();
                DisplayMap(map);
            }
        }
    }
    
    private static void MovePlayerMenu(Map map)
    {
        if (TryReadNumber("Введите X: ", out int x))
        {
            if (TryReadNumber("Введите Y: ", out int y))
            {
                Position position = new Position();
                position.X = x;
                position.Y = y;
                
                map.MovePlayer(position);
                Console.Clear();
                DisplayMap(map);
            }
        }
    }

    private static Map CreateSnapshotMenu(Map map)
    {
        Map snapshot = map.CreateSnapshot();
        Console.WriteLine("Снимок сохранён");
        return snapshot;
    }

    private static void RestoreMenu(Map? snapshot, Map map)
    {
        map.Restore(snapshot);
        DisplayMap(map);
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
}