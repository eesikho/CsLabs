namespace InventoryStacks;

public class ItemStack
{
    public string Item { get; private set; }
    public int Count { get; private set; }

    public ItemStack(string item, int count)
    {
        if (string.IsNullOrWhiteSpace(item))
        {
            throw new ArgumentException("Имя не может быть пустым");
        }

        if (count < 0)
        {
            throw new ArgumentException("Количество предметов не может быть отрицательным");
        }
        Item = item;
        Count = count;
    }

    public static ItemStack operator +(ItemStack a, ItemStack b)
    {
        if (a.Item != b.Item)
        {
            throw  new ArgumentException("Нельзя складывать разные предметы!");
        }
        return new ItemStack(a.Item, a.Count + b.Count);
    }

    public ItemStack[] Split(int parts)
    {
        if (Count >= parts && parts > 0)
        {
            ItemStack[] result = new ItemStack[parts];

            for (int i = 0; i < parts; i++)
            {
                int count = Count / parts;

                if (i == 0)
                {
                    count += Count % parts;
                }
                
                result[i] = new ItemStack(Item, count);
            }
            return result;
        }
        
        else
        {
            throw new ArgumentException("Недопустимое количество частей!");
        }
    }
    public static ItemStack[] operator -(ItemStack stack, int parts)
    {
        return stack.Split(parts);
    }

    public static bool operator ==(ItemStack a, ItemStack b)
    {
        return a.Item == b.Item && a.Count == b.Count; 
    }
    
    public static bool operator !=(ItemStack a, ItemStack b)
    {
        return !(a == b);
    }

    public static bool operator <(ItemStack a, ItemStack b)
    {
        if (a.Item != b.Item)
        {
            throw  new ArgumentException("Нельзя сравнивать разные предметы!");
        }
        return a.Count < b.Count;
    }
    public static bool operator >(ItemStack a, ItemStack b)
    {
        if (a.Item != b.Item)
        {
            throw  new ArgumentException("Нельзя сравнивать разные предметы!");
        }
        return a.Count > b.Count;
    }
    
    public override string ToString()
    {
        return $"{Item} x{Count}";
    }
}