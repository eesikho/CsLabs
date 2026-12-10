namespace RpgCharacter;

public class Program
{
    public static void Main()
    {
        string[] stats = ReadFile("..//..//..//character.txt");
        Character character = ParseStatsCharacter(stats);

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
                        character.PrintStats();
                        break;
                    }

                    case "2":
                    {
                        if (TryReadNumber("Введите урон: ", out int value))
                        {
                            character.TakeDamage(value);

                            if (character.IsDead)
                            {
                                Console.WriteLine("Персонаж погиб :(");
                            }
                        }

                        break;
                    }

                    case "3":
                    {
                        if (TryReadNumber("Введите количество HP: ", out int value))
                        {
                            character.RestoreHealth(value);
                        }

                        break;
                    }

                    case "4":
                    {
                        if (TryReadNumber("Введите количество опыта: ", out int value))
                        {
                            character.AddExperience(value);
                        }

                        break;
                    }

                    case "5":
                    {
                        if (TryReadNumber("Введите желаемый уровень: ", out int value))
                        {
                            character.SetLevel(value);
                        }

                        break;
                    }

                    case "6":
                    {
                        if (TryReadNumber("Сколько золота получить: ", out int value))
                        {
                            character.AddGold(value);
                        }

                        break;
                    }

                    case "7":
                    {
                        if (TryReadNumber("Сколько золота потратить: ", out int value))
                        {
                            character.RemoveGold(value);
                        }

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

    private static string[] ReadFile(string filePath)
    {
        string line = File.ReadAllText(filePath);
        string[] statsCharacter = line.Split('|');

        return statsCharacter;
    }

    private static Character ParseStatsCharacter(string[] statsCharacter)
    {
        string name = statsCharacter[0];
        string classCharacter = statsCharacter[1];
        int maxHealth = int.Parse(statsCharacter[2]);
        int level = int.Parse(statsCharacter[3]);
        int experience = int.Parse(statsCharacter[4]);
        int gold = int.Parse(statsCharacter[5]);
        int strength = int.Parse(statsCharacter[6]);
        int defense = int.Parse(statsCharacter[7]);

        return new Character(name, classCharacter, maxHealth, level, experience, gold, strength, defense);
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
        Console.WriteLine("1. Показать информацию о персонаже");
        Console.WriteLine("2. Получить урон");
        Console.WriteLine("3. Восстановить здоровье");
        Console.WriteLine("4. Получить опыт");
        Console.WriteLine("5. Повысить уровень");
        Console.WriteLine("6. Получить золото");
        Console.WriteLine("7. Потратить золото");
        Console.WriteLine("0. Выйти");
        Console.WriteLine();
        Console.Write("Выберите действие: ");
    }
}