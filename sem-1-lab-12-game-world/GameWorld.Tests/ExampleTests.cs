using GameReplay;

namespace GameWorld.Tests;

public class ExampleTests
{
    [Test]
    public void MonsterAndCampfire_ChangePlayerHealth()
    {
        Player player = new Player();
        GameObject monster = new Monster(5, 1);
        GameObject campfire = new Campfire(5, 4);

        monster.Interact(player);
        Assert.That(player.Health, Is.EqualTo(20));

        campfire.Interact(player);
        Assert.That(player.Health, Is.EqualTo(25));
    }

    [Test]
    public void Campfire_CanHealPlayerFromZero()
    {
        Player player = new Player();
        Campfire campfire = new Campfire(5, 4);

        player.TakeDamage(40);
        Assert.That(player.Health, Is.EqualTo(0));

        campfire.Interact(player);
        Assert.That(player.Health, Is.EqualTo(5));
    }

    [Test]
    public void Campfire_DoesNotHealAboveMaximum()
    {
        Player player = new Player();
        Campfire campfire = new Campfire(5, 4);
        player.TakeDamage(2);

        campfire.Interact(player);

        Assert.That(player.Health, Is.EqualTo(30));
    }

    [Test]
    public void Chest_OpensOnceAndChangesMapSymbol()
    {
        World world = World.Load("world.txt");
        GameObject? chest = world.ObjectSearch(7, 3);

        Assert.That(world.GetMapRows()[3][7], Is.EqualTo('C'));

        string? firstResult = chest?.Interact(world.Player);
        Assert.That(firstResult, Is.EqualTo("Сундук открыт"));
        Assert.That(world.GetMapRows()[3][7], Is.EqualTo('c'));

        string? secondResult = chest?.Interact(world.Player);
        Assert.That(secondResult, Is.EqualTo("Сундук уже открыт"));
    }

    [Test]
    public void ObjectSearch_ReturnsNullForEmptyAndOutsideCells()
    {
        World world = World.Load("world.txt");

        Assert.That(world.ObjectSearch(2, 2), Is.Null);
        Assert.That(world.ObjectSearch(world.Width, 2), Is.Null);
    }

    [Test]
    public void Step_UpdatesTheFrameAfterEachTurn()
    {
        World world = World.Load("world.txt");
        GameSession session = new GameSession(world, "interactions.txt");

        ReplayFrame start = session.GetFrame();
        Assert.That(start.CompletedSteps, Is.EqualTo(0));
        Assert.That(start.TotalSteps, Is.EqualTo(18));
        Assert.That(start.LastTarget, Is.Null);
        Assert.That(start.LogText, Is.Empty);

        session.Step();
        ReplayFrame first = session.GetFrame();
        Assert.That(first.CompletedSteps, Is.EqualTo(1));
        Assert.That(first.Health, Is.EqualTo(30));
        Assert.That(first.LastTarget, Is.EqualTo(new ReplayCell(5, 4)));

        session.Step();
        ReplayFrame second = session.GetFrame();
        Assert.That(second.CompletedSteps, Is.EqualTo(2));
        Assert.That(second.Health, Is.EqualTo(20));
        Assert.That(second.LastTarget, Is.EqualTo(new ReplayCell(5, 1)));
        Assert.That(second.LogText, Does.Contain("Ход 2 (5, 1)"));
    }
}
