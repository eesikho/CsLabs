namespace GameServer;

public class Server
{
    private readonly List<Player> _players = new List<Player>();
    private readonly Dictionary<string, Player> _playersByLogin = new Dictionary<string, Player>();

    public void AddPlayer(Player player)
    {
        if (IsLoginFree(player.Login))
        {
            _players.Add(player);
            _playersByLogin.Add(player.Login, player);
        }
        else
        {
            throw new InvalidOperationException($"Логин «{player.Login}» уже занят");
        }
    }
    public Player ConnectNewPlayer(string login, int level, int health)
    {
        
        Player player = new Player(login, level, health, true);
        AddPlayer(player);
        return player;
        
    }

    public Player[] GetListPlayers()
    {
        return _players.ToArray();
    }
    public void ConnectPlayer(string login)
    {
        Player player = FindPlayer(login);

        if (player.IsOnline)
        {
            throw new InvalidOperationException($"Игрок «{login}» уже подключён");
        }
        
        player.Online();
    }
    
    public void DisconnectPlayer(string login)
    {
        Player player = FindPlayer(login);

        if (!player.IsOnline)
        {
            throw new InvalidOperationException($"Игрок «{login}» уже отключён");
        }

        player.Offline();
    }

    public Player FindPlayer(string login)
    {
        if (_playersByLogin.ContainsKey(login))
        {
            Player player = _playersByLogin[login];
            return player;
        }
        else
        {
            throw new InvalidOperationException($"Игрок с логином «{login}» не найден");
        }
    }

    // public Player FindPlayer(string login)
    // {
    //     foreach (Player player in _players)
    //     {
    //         if (player.Login == login)
    //         {
    //             return player;
    //         }
    //     }
    //     
    //     throw new InvalidOperationException($"Игрок с логином «{login}» не найден");
    // }

    public Player ChangeStats(string login, int level, int health)
    {
        Player player = FindPlayer(login);
        player.UpdateStats(level, health);
        return  player;
    }

    private bool IsLoginFree(string login)
    {
        if (_playersByLogin.ContainsKey(login))
        {
            return false;
        }
        else
        {
            return true;
        }
    }
}