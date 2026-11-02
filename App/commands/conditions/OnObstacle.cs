using App.game;

namespace App.commands.conditions;

public class OnObstacle : Condition
{
    public override bool Evaluate(GameState gameState)
    {
        return gameState.Level[gameState.Player.X, gameState.Player.Y] == TileType.Obstacle;
    }

    public override string ToString()
    {
        return "OnObstacle";
    }
}