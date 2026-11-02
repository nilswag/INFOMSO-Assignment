using App.game;

namespace App.commands.conditions;

public abstract class Condition
{
    public abstract bool Evaluate(GameState gameState);
    public abstract override string ToString();
}