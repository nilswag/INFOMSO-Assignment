using App.game;

namespace App.commands;

public class Move(int steps) : Command
{
    public int Steps { get; } = steps;

    public override void Execute(GameState gameState, Type programType)
    {
        gameState.Player.Move(Steps);
    }

    public override string ToString()
    {
        return $"Move {Steps}";
    }
}