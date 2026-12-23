namespace App.game;

public class Level
{
    public int Width { get; } = 10;
    public int Height { get; } = 10;
    private TileType[,] _grid;

    public Level()
    {
        _grid = new TileType[Width, Height];
    }

    public Level(int width, int height)
    {
        Width = width;
        Height = height;
        _grid = new TileType[Width, Height];
    }

    public TileType this[int x, int y]
    {
        get => _grid[x, y];
    }
}