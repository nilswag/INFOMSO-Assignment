using App.game;

namespace App.commands.conditions;

public class OnEmpty : Condition
{
    public override bool Evaluate(GameState gameState)
    {
        return gameState.Level[gameState.Player.X, gameState.Player.Y] == TileType.Empty;
    }

    public override string ToString()
    {
        return "OnEmpty";
    }
}