using App.commands.conditions;
using App.game;
using App.parsing;

namespace App.commands;

public class If(Condition condition) : CommandBody, IBuildable<If>
{
    public Condition Condition { get; } = condition;

    public static If FromNode(Node node)
    {
        var ifCommand = new If(ConditionParser.ParseCondition(node.Args));

        foreach (var child in node.Children)
            ifCommand.AddChild(CommandFactory.Build(child), node.ProgramType);

        return ifCommand;
    }

    public override void Execute(GameState gameState, Type programType)
    {
        if (Condition.Evaluate(gameState))
            ExecuteBody(gameState, programType);
    }

    public override string ToString()
    {
        return $"If {Condition.ToString()}";
    }
}
