using App.commands.conditions;
using App.game;

namespace App.commands;

public class If(Condition condition) : CommandBody
{
    public Condition Condition { get; } = condition;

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
