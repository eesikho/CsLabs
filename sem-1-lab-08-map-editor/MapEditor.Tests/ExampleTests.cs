namespace MapEditor.Tests;

public class MapTests
{
    [Test]
    public void Restore_ReturnsSavedPlayerPosition()
    {
        string path = Path.Combine(TestContext.CurrentContext.TestDirectory, "map.txt");
        Map map = Map.LoadMap(path);
        Map snapshot = map.CreateSnapshot();

        map.MovePlayer(new Position { X = 2, Y = 2 });
        map.Restore(snapshot);

        Assert.That(map.Player?.Position.X, Is.EqualTo(5));
        Assert.That(map.Player?.Position.Y, Is.EqualTo(3));
    }

    [Test]
    public void CreateMap_FillsCellsWithGround()
    {
        Map map = Map.CreateMap(4, 3);

        Assert.That(map.Width, Is.EqualTo(4));
        Assert.That(map.Height, Is.EqualTo(3));
        Assert.That(map.Player, Is.Null);

        for (int y = 0; y < map.Height; y++)
        {
            for (int x = 0; x < map.Width; x++)
            {
                Assert.That(map.Cells[y, x].Symbol, Is.EqualTo('.'));
            }
        }
    }

    [Test]
    public void ChangeCell_ChangesSelectedSymbol()
    {
        Map map = Map.CreateMap(4, 3);
        Position position = new Position { X = 2, Y = 1 };

        map.ChangeCell(position, 'W');

        Assert.That(map.Cells[1, 2].Symbol, Is.EqualTo('W'));
        Assert.That(map.Cells[2, 1].Symbol, Is.EqualTo('.'));
    }

    [Test]
    public void MovePlayer_ChangesPlayerPosition()
    {
        Map map = Map.CreateMap(4, 3);
        map.PlacePlayer(new Position { X = 1, Y = 1 });

        map.MovePlayer(new Position { X = 2, Y = 1 });

        Assert.That(map.Player?.Position.X, Is.EqualTo(2));
        Assert.That(map.Player?.Position.Y, Is.EqualTo(1));
    }

    [Test]
    public void Restore_CanRestoreSameSnapshotTwice()
    {
        Map map = Map.CreateMap(4, 3);
        Position position = new Position { X = 2, Y = 1 };
        map.ChangeCell(position, 'W');
        Map snapshot = map.CreateSnapshot();

        map.ChangeCell(position, '#');
        map.Restore(snapshot);
        Assert.That(map.Cells[1, 2].Symbol, Is.EqualTo('W'));

        map.ChangeCell(position, '^');
        map.Restore(snapshot);
        Assert.That(map.Cells[1, 2].Symbol, Is.EqualTo('W'));
    }

    [Test]
    public void MovePlayer_RejectsPositionOutsideMap()
    {
        Map map = Map.CreateMap(4, 3);
        map.PlacePlayer(new Position { X = 1, Y = 1 });

        try
        {
            map.MovePlayer(new Position { X = 4, Y = 1 });
        }
        catch (InvalidOperationException)
        {
            Assert.That(map.Player?.Position.X, Is.EqualTo(1));
            Assert.That(map.Player?.Position.Y, Is.EqualTo(1));
            return;
        }

        Assert.Fail("Перемещение за пределы карты должно вызвать исключение.");
    }
}
