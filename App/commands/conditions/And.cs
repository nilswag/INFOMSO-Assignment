using App.game;

namespace App.commands.conditions;

public class And(Condition left, Condition right) : Condition
{
    public Condition Left { get; } = left;
    public Condition Right { get; } = right;

    public override bool Evaluate(GameState gameState)
    {
        return Left.Evaluate(gameState) && Right.Evaluate(gameState);
    }

    public override string ToString()
    {
        return $"{Left.ToString()} and {Right.ToString()}";
    }
}