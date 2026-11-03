using App.game;

namespace App.commands.conditions;

public class Not(Condition condition) : Condition
{
    public Condition Condition { get; } = condition;

    public override bool Evaluate(GameState gameState)
    {
        return !Condition.Evaluate(gameState);
    }

    public override string ToString()
    {
        return $"Not {Condition.ToString()}";
    }
}