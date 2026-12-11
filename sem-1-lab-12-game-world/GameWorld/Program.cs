namespace GameReplay;

public class Program
{
    public static void Main()
    {
        World world = World.Load("..//..//..//world.txt");
        GameSession session = new GameSession(world, "..//..//..//interactions.txt");

        ReplayScreen.Run(session);
    }
}