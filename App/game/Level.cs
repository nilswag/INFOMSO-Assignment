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
}