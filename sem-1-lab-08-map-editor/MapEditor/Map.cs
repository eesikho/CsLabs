namespace MapEditor;

public class Map
{
    public Cell[,] Cells;
    public int Width;
    public int Height;
    public Player? Player;

    public Map(Cell[,] cells, int width, int height)
    {
        Cells = cells;
        Width = width;
        Height = height;
    }
    public static Map LoadMap(string path)
    {
        string[] loadedMap = File.ReadAllLines(path);
        
        string[] size = loadedMap[0].Split("|");
        int width = int.Parse(size[0]);
        int height = int.Parse(size[1]);
        
        Cell[,] cells = new Cell[height, width];

        for (int h = 0; h < height; h++)
        {
            for (int w = 0; w < width; w++)
            {
                cells[h, w].Symbol = loadedMap[h + 1][w];
            }
        }
        
        Map map = new Map(cells, width, height);
        map.Player = FindPlayer(map);
        return map;
    }
    
    public static Map CreateMap(int width, int height)
    {
        if (width <= 0 || height <= 0)
        {
            throw new InvalidOperationException("Ширина и высота должны быть больше нуля!");
        }

        Cell[,] cells = new Cell[height, width];

        for (int h = 0; h < height; h++)
        {
            for (int w = 0; w < width; w++)
            {
                cells[h, w].Symbol = '.';
            }
        }
        
        return new Map(cells, width, height);
    }
    
    public static Player? FindPlayer(Map map)
    {
        for (int h = 0; h < map.Height; h++)
        {
            for (int w = 0; w < map.Width; w++)
            {
                if (map.Cells[h, w].Symbol == 'P')
                {
                    Player player = new Player();
                    Position position = new Position();
                    position.X = w;
                    position.Y = h;
                    player.Position = position;
                    map.Cells[h, w].Symbol = '.';
                    
                    return player;
                }
            }
        }

        return null;
    }
    
    public void ChangeCell(Position position, char symbol)
    {
        if (position.X < 0 || position.X >= Width || position.Y < 0 || position.Y >= Height)
        {
            throw new InvalidOperationException("Координаты за пределами карты");
        }
        if (symbol != '.' && symbol != '#' && symbol != 'W' && symbol != '^')
        {
            throw new InvalidOperationException("Недопустимый символ клетки.");
        }

        Cells[position.Y, position.X].Symbol = symbol;
    }
    
    public void PlacePlayer(Position position)
    {
        if (position.X < 0 || position.X >= Width || position.Y < 0 || position.Y >= Height)
        {
            throw new InvalidOperationException("Координаты за пределами карты");
        }

        Player player = new Player();
        player.Position = position;
        Player = player;
    }
    
    public void MovePlayer(Position position)
    {
        if (Player == null)
        {
            throw new InvalidOperationException("Сначала разместите игрока");
        }
        
        if (position.X < 0 || position.X >= Width || position.Y < 0 || position.Y >= Height)
        {
            throw new InvalidOperationException("Координаты за пределами карты");
        }

        Player player = Player.Value;
        player.Position = position;
        Player = player;
    }
    
    public Map CreateSnapshot()
    {
        Cell[,] copyCells = new Cell[Height, Width];

        for (int h = 0; h < Height; h++)
        {
            for (int w = 0; w < Width; w++)
            {
                copyCells[h, w] = Cells[h, w];
            }
        }

        Map snapshot = new Map(copyCells, Width, Height);
        snapshot.Player = Player;

        return snapshot;
    }

    public void Restore(Map snapshot)
    {
        if (snapshot == null)
        {
            throw new InvalidOperationException("Нет сохраненного снимка");
        }
        Map copy = snapshot.CreateSnapshot();

        Cells = copy.Cells;
        Width = copy.Width;
        Height = copy.Height;
        Player = copy.Player;
    }
}