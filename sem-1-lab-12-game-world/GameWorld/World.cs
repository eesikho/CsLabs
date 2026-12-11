namespace GameReplay;

public class World
{
    private readonly char[,] _symbols;
    private readonly GameObject?[,] _objects;
    
    public int Width { get; }
    public int Height { get; }
    public Player Player { get;}
    
    private World(int width, int height, char[,] symbols, GameObject?[,] objects)
    {
        Width = width;
        Height = height;
        _symbols = symbols;
        _objects = objects;
        Player = new Player();
    }
    
    public static World Load(string path)
    {
        string[] loadedMap = File.ReadAllLines(path);

        string[] size = loadedMap[0].Split("|");
        int width = int.Parse(size[0]);
        int height = int.Parse(size[1]);
        
        char[,] symbols = new char[width, height];
        GameObject?[,] objects = new GameObject?[width, height];
        
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                char symbol = loadedMap[y + 1][x];
                symbols[x, y] = symbol;

                if (symbol == 'M')
                {
                    objects[x, y] = new Monster(x, y);
                }
                else if (symbol == 'F')
                {
                    objects[x, y] = new Campfire(x, y);
                }
                else if (symbol == 'C')
                {
                    objects[x, y] = new Chest(x, y);
                }
            }
        }
        return new World(width, height, symbols, objects);
    }

    public GameObject? ObjectSearch(int x, int y)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height)
        {
            return null;
        }

        return _objects[x, y];
    }
    
    public string[] GetMapRows()
    {
        string[] rows = new string[Height];

        for (int y = 0; y < Height; y++)
        {
            char[] row = new char[Width];

            for (int x = 0; x < Width; x++)
            {
                GameObject? gameObject = _objects[x, y];

                if (gameObject != null)
                {
                    row[x] = gameObject.MapSymbol;
                }
                else
                {
                    row[x] = _symbols[x, y];
                }
            }

            rows[y] = new string(row);
        }

        return rows;
    }
}