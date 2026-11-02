using App.game;

namespace App.commands.conditions;

public class IsObstacle : Condition
{
    public override bool Evaluate(GameState gameState)
    {
        return gameState.Level[gameState.Player.X, gameState.Player.Y] == TileType.Obstacle;
    }
}