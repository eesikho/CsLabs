namespace GameReplay;

public sealed class Campfire : GameObject
{
    public Campfire(int x, int y) : base(x, y){}
    
    public override char MapSymbol
    {
        get
        {
            return 'F';
        }
    }
    
    public override string Interact(Player player)
    {
        int healthBefore = player.Health;
        player.Heal(5);
        int regeneration = player.Health - healthBefore;
        return $"Костёр восстановил {regeneration} HP. Здоровье: {player.Health}";
    }
}