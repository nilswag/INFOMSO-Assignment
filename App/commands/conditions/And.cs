using App.game;
using App.parsing;

namespace App.commands.conditions;

public class And(Condition left, Condition right) : Condition, IBuildable<And>
{
    public Condition Left { get; } = left;
    public Condition Right { get; } = right;

    public static And FromNode(Node node)
    {
        node.ExpectArgs(0);
        node.ExpectChildren(2);
        return new(ConditionFactory.Build(node.Children[0]), ConditionFactory.Build(node.Children[1]));
    }

    public override bool Evaluate(GameState gameState)
    {
        return Left.Evaluate(gameState) && Right.Evaluate(gameState);
    }

    public override string ToString()
    {
        return $"{Left.ToString()} and {Right.ToString()}";
    }
}