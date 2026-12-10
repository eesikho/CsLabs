namespace GameServer.Tests;

public class ServerTests
{
    [Test]
    public void FindPlayer_ReturnsExpectedPlayer()
    {
        Server server = new Server();
        server.AddPlayer(new Player("OldMiner", 4, 30, false));
        server.AddPlayer(new Player("PixelMage", 12, 75, true));

        Player player = server.FindPlayer("PixelMage");

        Assert.That(player.Login, Is.EqualTo("PixelMage"));
        Assert.That(player.Level, Is.EqualTo(12));
    }

    [Test]
    public void ConnectNewPlayer_AddsOnlinePlayerToList()
    {
        Server server = new Server();

        Player player = server.ConnectNewPlayer("Mage", 2, 100);

        Player[] players = server.GetListPlayers();
        Assert.That(players.Length, Is.EqualTo(1));
        Assert.That(players[0], Is.SameAs(player));
        Assert.That(player.IsOnline, Is.True);
    }

    [Test]
    public void DisconnectPlayer_SetsPlayerOffline()
    {
        Server server = new Server();
        server.ConnectNewPlayer("Mage", 2, 100);

        server.DisconnectPlayer("Mage");

        Player player = server.FindPlayer("Mage");
        Assert.That(player.IsOnline, Is.False);
    }

    [Test]
    public void ConnectPlayer_SetsExistingPlayerOnline()
    {
        Server server = new Server();
        server.AddPlayer(new Player("Mage", 2, 100, false));

        server.ConnectPlayer("Mage");

        Player player = server.FindPlayer("Mage");
        Assert.That(player.IsOnline, Is.True);
        Assert.That(server.GetListPlayers().Length, Is.EqualTo(1));
    }

    [Test]
    public void ChangeStats_UpdatesLevelAndHealth()
    {
        Server server = new Server();
        Player player = server.ConnectNewPlayer("Mage", 2, 100);

        server.ChangeStats("Mage", 3, 80);

        Assert.That(player.Level, Is.EqualTo(3));
        Assert.That(player.Health, Is.EqualTo(80));
    }

    [Test]
    public void ConnectNewPlayer_RejectsDuplicateLogin()
    {
        Server server = new Server();
        Player original = server.ConnectNewPlayer("Mage", 2, 100);

        try
        {
            server.ConnectNewPlayer("Mage", 5, 50);
        }
        catch (InvalidOperationException)
        {
            Assert.That(server.GetListPlayers().Length, Is.EqualTo(1));
            Assert.That(server.FindPlayer("Mage"), Is.SameAs(original));
            return;
        }

        Assert.Fail("Повторный логин должен вызвать исключение.");
    }
}
