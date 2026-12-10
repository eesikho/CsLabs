namespace RpgCharacter;

public class Character
{
    private readonly string _name;
    private readonly string _classCharacter;
    private readonly int _maxHealth;
    public int Level { get; private set; }
    public int Experience { get; private set; }
    public int Gold { get; private set; }
    private readonly int _strength;
    private readonly int _defense;
    public int Health { get; private set; }
    public bool IsDead
    {
        get { return Health == 0; }
    }
    public Character(string name, string classCharacter, int maxHealth, int level, int experience, int gold, int strength, int defense)
    {
        _name = name;
        _classCharacter = classCharacter;
        _maxHealth = maxHealth;
        Level = level;
        Experience = experience;
        Gold = gold;
        _strength = strength;
        _defense = defense;
        Health = maxHealth;
    }
    
    public void PrintStats()
    {
        Console.WriteLine("Текущая информацию о персонаже");
        Console.WriteLine("");
        Console.WriteLine($"Имя: {_name}");
        Console.WriteLine($"Класс персонажа: {_classCharacter}");
        Console.WriteLine($"Максимальное здоровье: {_maxHealth}");
        Console.WriteLine($"Текущее здоровье: {Health}");
        Console.WriteLine($"Уровень: {Level}");
        Console.WriteLine($"Опыт: {Experience}");
        Console.WriteLine($"Золото: {Gold}");
        Console.WriteLine($"Сила: {_strength}");
        Console.WriteLine($"Защита: {_defense}");
    }

    public void TakeDamage(int value)
    {
        if (value < 0)
        {
            throw new InvalidOperationException("Урон не может быть отрицательным"); 
        }
        
        if (Health == 0)
        {
            throw new InvalidOperationException("Персонаж уже мёртв :(");
        }
        
        Health -= value;
        
        if (Health <= 0)
        {
            Health = 0;
        }
    }

    public void RestoreHealth(int value)
    {
        if (value < 0)
        {
            throw new InvalidOperationException("Восстановление здоровья не может быть отрицательным");
        }
        
        if (Health == 0)
        {
            throw new InvalidOperationException("Персонаж уже мёртв :(");
        }
        
        if (Health == _maxHealth)
        {
            throw new InvalidOperationException("Нельзя сделать здоровье больше максимального");
        }

        Health += Math.Min(value, _maxHealth - Health);
    }

    public void AddExperience(int value)
    {
        if (value < 0)
        {
            throw new InvalidOperationException("Нельзя начислить отрицательное количество опыта");
        }
        
        if (value > int.MaxValue - Experience)
        {
            throw new InvalidOperationException("Слишком много опыта для начисления");
        }
        
        Experience += value;
    }
    
    public void SetLevel(int value)
    {
        if (value < Level)
        {
            throw new InvalidOperationException("Нельзя уменьшать уровень");
        }
        
        Level = value;
    }

    public void AddGold(int value)
    {
        if (value < 0)
        {
            throw new InvalidOperationException("Нельзя добавить отрицательное количество золота");
        }

        if (value > int.MaxValue - Gold)
        {
            throw new InvalidOperationException("Слишком большое количество золота для добавления");
        }
        
        Gold += value;
    }

    public void RemoveGold(int value)
    {
        if (value < 0)
        {
            throw new InvalidOperationException("Нельзя вычесть отрицательное количество золота");
        }

        if (value > Gold)
        {
            throw new InvalidOperationException("Недостаточно золота");
        }
        
        Gold -= value;
    }
}