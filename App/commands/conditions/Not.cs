using System.Xml.Serialization;
using App.game;
using App.parsing;

namespace App.commands.conditions;

public class Not(Condition condition) : Condition, IBuildable<Not>
{
    public Condition Condition { get; } = condition;

    public static Not FromNode(Node node)
    {
        node.ExpectArgs(0);
        node.ExpectChildren(1);
        return new(ConditionFactory.Build(node.Children[0]));
    }

    public override bool Evaluate(GameState gameState)
    {
        return !Condition.Evaluate(gameState);
    }

    public override string ToString()
    {
        return $"Not {Condition.ToString()}";
    }
}