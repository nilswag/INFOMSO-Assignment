using App.game;
using App.parsing;

namespace App.commands.conditions;

public class ObstacleAhead : Condition, IBuildable<ObstacleAhead>
{
    public static ObstacleAhead FromNode(Node node)
    {
        node.ExpectArgs(0);
        node.ExpectChildren(0);
        return new();
    }

    public override bool Evaluate(GameState gameState)
    {
        var player = gameState.Player;
        int xa = 0, ya = 0;
        switch (player.Facing)
        {
            case Facing.North:
                ya = -1;
                break;
            case Facing.East:
                xa = 1;
                break;
            case Facing.South:
                ya = 1;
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