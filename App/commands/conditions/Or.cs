using App.game;
using App.parsing;

namespace App.commands.conditions;

public class Or(Condition left, Condition right) : Condition, IBuildable<Or>
{
    public Condition Left { get; } = left;
    public Condition Right { get; } = right;

    public static Or FromNode(Node node)
    {
        node.ExpectArgs(0);
        node.ExpectChildren(2);
        return new(ConditionFactory.Build(node.Children[0]), ConditionFactory.Build(node.Children[1]));
    }

    public override bool Evaluate(GameState gameState)
    {
        return Left.Evaluate(gameState) || Right.Evaluate(gameState);
    }

    public override string ToString()
    {
        return $"{Left.ToString()} or {Right.ToString()}";
    }
}