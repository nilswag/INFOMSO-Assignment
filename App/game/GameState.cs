namespace App.game;

public class GameState
{
    public Level Level { get; } = new();
    public Player Player { get; } = new();
    public List<string> Trace { get; } = [];
}