using App.game;

namespace App.commands.conditions;

public class ObstacleAhead : Condition
{
    public override bool Evaluate(GameState gameState)
    {
        var player = gameState.Player;
        int xa = 0, ya = 0;
        switch (player.Facing)
        {
            case Facing.North:
                ya = 1;
                break;
            case Facing.East:
                xa = 1;
                break;
            case Facing.South:
                ya = -1;
                break;
            case Facing.West:
                xa = -1;
                break;
        }

        var x = player.X + xa;
        var y = player.Y + ya;

        if (x < 0 || x >= gameState.Level.Width) return true;
        if (y < 0 || y >= gameState.Level.Height) return true;
        return gameState.Level[gameState.Player.X + xa, gameState.Player.Y + ya] == TileType.Obstacle;
    }

    public override string ToString()
    {
        return "ObstacleAhead";
    }
}