using App.commands.conditions;
using App.game;
using App.parsing;

namespace App.commands;

public class RepeatUntil(Condition condition) : CommandBody, IBuildable<RepeatUntil>
{
    public Condition Condition { get; } = condition;

    public static RepeatUntil FromNode(Node node)
    {
        node.ExpectArgs(0);

        var repeatUntil = new RepeatUntil(ConditionParser.ParseCondition(node.Args));

        foreach (var child in node.Children)
            repeatUntil.AddChild(CommandFactory.Build(child), node.ProgramType);

        return repeatUntil;
    }

    public override void Execute(GameState gameState, Type programType)
    {
        while (Condition.Evaluate(gameState))
            ExecuteBody(gameState, programType);
    }

    public override string ToString()
    {
        return $"RepeatUntil {Condition.ToString()}";
    }
}