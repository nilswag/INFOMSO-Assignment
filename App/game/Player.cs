namespace App.game;

public class Player
{
    public int X { get; private set; } = 0;
    public int Y { get; private set; } = 0;
    public Facing Facing { get; set; } = Facing.East;

    private readonly List<(int X, int Y)> _path = [(0, 0)];
    public IReadOnlyList<(int X, int Y)> Path => _path;

    /// <summary>Moves the player in the facing direction and records the destination</summary>
    public void Move(int steps)
    {
        // Convert facing to offset
        int xa = 0, ya = 0;
        switch (Facing)
        {
            case Facing.North:
                ya = -1;
                break;
            case Facing.East:
                xa = 1;
                break;
            case Facing.South:
                ya = 1;
                break;
            case Facing.West:
                xa = -1;
                break;
        }

        X += xa * steps;
        Y += ya * steps;
        _path.Add((X, Y));
    }
}