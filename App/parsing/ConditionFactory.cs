using App.commands.conditions;

namespace App.parsing;

public static class ConditionFactory
{
    private static readonly NodeFactory<Condition> _factory = new("condition")
    {
        ["and"] = And.FromNode,
        ["not"] = Not.FromNode,
        ["obstacleahead"] = ObstacleAhead.FromNode,
        ["or"] = Or.FromNode,
        ["isfacing"] = IsFacing.FromNode
    };

    public static Condition Build(Node node) => _factory.Build(node);
}