using App.game;
using App.parsing;

namespace App.commands;

public class Move(int steps) : Command, IBuildable<Move>
{
    public int Steps { get; } = steps;

    public static Move FromNode(Node node)
    {
        node.ExpectArgs(1);
        node.ExpectChildren(0);
        return new(node.IntArg(0));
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