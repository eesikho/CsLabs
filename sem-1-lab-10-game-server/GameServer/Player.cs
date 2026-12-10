namespace GameServer;

public class Player
{
    public string Login { get; private set; }
    public int Level { get; private set; }
    public int Health { get; private set; }
    public bool IsOnline { get; private set; }


    public Player(string login, int level, int health, bool isOnline)
    {
        Login = login;
        Level = level;
        Health = health;
        IsOnline = isOnline;
    }

    public void Offline()
    {
        IsOnline = false;
    }
    public void Online()
    {
        IsOnline = true;
    }
    
    public void UpdateStats(int level, int health)
    {
        Level = level;
        Health = health;
    }
}