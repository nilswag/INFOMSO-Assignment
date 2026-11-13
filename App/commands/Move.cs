using App.game;
using App.parsing;

namespace App.commands;

public class Move(int steps) : Command, IBuildable<Move>
{
    public int Steps { get; } = steps;

    public static Move FromNode(Node node)
    {
        throw new NotImplementedException();
    }

    public override void Execute(GameState gameState, Type programType)
    {
        gameState.Player.Move(Steps);
    }

    public override string ToString()
    {
        return $"Move {Steps}";
    }
}