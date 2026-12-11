using System.Text;

namespace GameReplay;

public static class GameLogExtensions
{
    public static void AppendGameEvent(
        this StringBuilder log, int step, int x, int y, string result)
    {
        log.AppendLine($"Ход {step} ({x}, {y}): {result}");
    }
}