using App.game;
using App.parsing;

namespace App.commands;

public class Turn(Direction direction) : Command, IBuildable<Turn>
{
    public Direction Direction { get; } = direction;

    public static Turn FromNode(Node node)
    {
        node.ExpectArgs(1);

        return node.Args[0].ToLowerInvariant() switch
        {
            "left" => new Turn(Direction.Left),
            "right" => new Turn(Direction.Right),
            _ => throw new Exception($"Unknown turn direction '{node.Args[0]}'")
        };
    }
    
    public override void Execute(GameState gameState, Type programType)
    {
        var player = gameState.Player;
        var arr = Enum.GetValues<Facing>();

        var index = (int)player.Facing + (int)Direction;
        index %= 4;
        if (index < 0)
            index = 3;

        player.Facing = arr[index];
    }

    public override string ToString()
    {
        return $"Turn {Direction.ToString().ToLower()}";
    }
}