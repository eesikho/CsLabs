namespace GameReplay;

public sealed class Player
{
    public int Health { get; private set; } = 30;

    public void TakeDamage(int amount)
    {
        Health = Math.Max(0, Health - amount);
    }

    public void Heal(int amount)
    {
        Health += Math.Min(amount, 30 - Health);
    }
}