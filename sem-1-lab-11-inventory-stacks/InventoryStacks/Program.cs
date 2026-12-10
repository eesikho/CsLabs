namespace InventoryStacks;

class Program
{
    static void Main()
    {
        List<ItemStack> stacks = LoadStacks("..//..//..//stacks.txt");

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
                        CreateNewStack(stacks);
                        break;
                    }
                    case "2":
                    {
                        CombineStacks(stacks);
                        break;
                    }
                    case "3":
                    {
                        SplitStackMenu(stacks);
                        break;
                    }
                    case "4":
                    {
                        CompareStacks(stacks);
                        break;
                    }
                    case "5":
                    {
                        DisplayStacks(stacks);
                        break;
                    }
                    case "0":
                    {
                        return;
                    }
                }
            }
            catch (ArgumentException  ex)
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
        Console.WriteLine("1. Создать стопку");
        Console.WriteLine("2. Объединить стопки");
        Console.WriteLine("3. Разделить стопку");
        Console.WriteLine("4. Сравнить стопки");
        Console.WriteLine("5. Показать все стопки");
        Console.WriteLine("0. Выход");
        Console.WriteLine();
        Console.Write("Выберите действие: ");
    }
    
    private static void CreateNewStack(List<ItemStack> stacks)
    {
        Console.Write("Введите название предмета: ");
        string item = Console.ReadLine();
        if (TryReadNumber("Введите количество предметов: ", out int count))
        {
            ItemStack newItemStack = new ItemStack(item, count);
            stacks.Add(newItemStack);
        }
    }

    private static void CombineStacks(List<ItemStack> stacks)
    {
        Console.WriteLine("Инвернтарь:");
        DisplayStacks(stacks);
        Console.WriteLine();
        
        if (TryReadNumber("Введите номер стопки: ", out int numberItemStack1) && numberItemStack1 >= 0 && numberItemStack1 <  stacks.Count)
        {
            if (TryReadNumber("Введите номер стопки: ", out int numberItemStack2) && numberItemStack2 >= 0 && numberItemStack2 <  stacks.Count)
            {
                if (numberItemStack1 == numberItemStack2)
                {
                    Console.WriteLine("Выберите две разные стопки.");
                    return;
                }
                ItemStack combined = stacks[numberItemStack1] + stacks[numberItemStack2];
                stacks[numberItemStack1] = combined;
                stacks.RemoveAt(numberItemStack2);
                
                Console.WriteLine($"Итог: {combined}");
            }
        }
    }

    private static void SplitStackMenu(List<ItemStack> stacks)
    {
        Console.WriteLine("Инвернтарь:");
        DisplayStacks(stacks);
        Console.WriteLine();
        
        if (!TryReadNumber("Введите номер стопки: ", out int index))
        {
            return;
        }

        if (index < 0 || index >= stacks.Count)
        {
            Console.WriteLine("Такой стопки нет");
            return;
        }

        if (!TryReadNumber("На сколько разделить стопку?: ", out int parts))
        {
            return;
        }
        
        ItemStack[] result = stacks[index].Split(parts);
        stacks.RemoveAt(index);

        foreach (ItemStack stack in result)
        {
            stacks.Add(stack);
        }
        
        Console.Clear();
        Console.WriteLine("Инвернтарь:");
        DisplayStacks(stacks);
    }

    private static void CompareStacks(List<ItemStack> stacks)
    {
        Console.WriteLine("Инвернтарь:");
        DisplayStacks(stacks);
        Console.WriteLine();
        
        if (TryReadNumber("Введите номер стопки: ", out int numberItemStack1) && numberItemStack1 >= 0 && numberItemStack1 <  stacks.Count)
        {
            if (TryReadNumber("Введите номер стопки: ", out int numberItemStack2) && numberItemStack2 >= 0 && numberItemStack2 <  stacks.Count)
            {
                ItemStack first = stacks[numberItemStack1];
                ItemStack second = stacks[numberItemStack2];

                if (first.Item != second.Item)
                {
                    Console.WriteLine("В стопках разные предметы");
                }
                else if (first < second)
                {
                    Console.WriteLine("В первой стопке меньше предметов");
                }
                else if (first > second)
                {
                    Console.WriteLine("В первой стопке больше предметов");
                }
                else
                {
                    Console.WriteLine("Стопки равны");
                }
            }
        }
    }
    private static List<ItemStack> LoadStacks(string filePath)
    {
        List<ItemStack> itemStackList = new List<ItemStack>();
        foreach (string line in File.ReadAllLines(filePath))
        {
            string[] infoStack = line.Split('|');

            string item = infoStack[0];
            int count = int.Parse(infoStack[1]);
            itemStackList.Add(new ItemStack(item, count));
        }

        return itemStackList;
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

    private static void DisplayStacks(List<ItemStack> stacks)
    {
        for (int i = 0; i < stacks.Count; i++)
        {
            ItemStack stack = stacks[i];
            Console.WriteLine($"{i}. {stack}");
        }
    }
}