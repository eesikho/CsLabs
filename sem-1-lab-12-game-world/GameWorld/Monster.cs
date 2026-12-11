namespace GameReplay;

public sealed class Monster : GameObject
{
    public Monster(int x, int y) : base(x, y){}

    public override char MapSymbol
    {
        get
        {
            return 'M';
        }
    }

    public override string Interact(Player player)
    {
        player.TakeDamage(10);
        return $"Монстр нанёс 10 урона. Здоровье: {player.Health}";
    }
}