using System.Text;

namespace GameReplay;

public class GameSession : IReplaySession
{
    private readonly World _world;
    private readonly List<(int X, int Y)> _interactions;
    private readonly StringBuilder _log = new StringBuilder();
    private int _nextStep = 0;
    
    public  GameSession(World world, string path)
    {
        _world = world;
        _interactions = LoadInteractions(path);
    }

    private static List<(int X, int Y)> LoadInteractions(string path)
    {
        List<(int X, int Y)> interactions = new List<(int X, int Y)>();

        foreach (string line in File.ReadAllLines(path))
        {
            string[] parts = line.Split('|');

            int x = int.Parse(parts[0]);
            int y = int.Parse(parts[1]);

            interactions.Add((x, y));
        }

        return interactions;
    }
    
    public void Step()
    {
        if (_nextStep >= _interactions.Count)
        {
            return;
        }

        var target = _interactions[_nextStep];
        GameObject? gameObject = _world.ObjectSearch(target.X, target.Y);

        string result;
        if (gameObject == null)
        {
            result = "Объект для взаимодействия отсутствует";
        }
        else
        {
            result = gameObject.Interact(_world.Player);
        }

        _nextStep++;
        _log.AppendGameEvent(_nextStep, target.X, target.Y, result);

        if (_nextStep == _interactions.Count)
        {
            _log.AppendLine($"Итоговое здоровье: {_world.Player.Health}");
            File.WriteAllText("game.log", _log.ToString());
        }
    }

    public ReplayFrame GetFrame()
    {
        ReplayCell? lastTarget = null;

        if (_nextStep > 0)
        {
            var target = _interactions[_nextStep - 1];
            lastTarget = new ReplayCell(target.X, target.Y);
        }

        return new ReplayFrame(_world.GetMapRows(), _world.Player.Health, _nextStep, _interactions.Count, lastTarget, _log.ToString());
    }
}