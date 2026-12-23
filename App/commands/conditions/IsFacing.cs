using App.game;
using App.parsing;

namespace App.commands.conditions;

// True when the player faces the requested direction
public class IsFacing(Facing facing) : Condition, IBuildable<IsFacing>
{
    public Facing Facing { get; } = facing;

    public static IsFacing FromNode(Node node)
    {
        node.ExpectArgs(1);
        node.ExpectChildren(0);

        var facing = node.Args[0].ToLower() switch
        {
            "north" => Facing.North,
            "east" => Facing.East,
            "south" => Facing.South,
            "west" => Facing.West,
            _ => throw new Exception($"Unknown facing direction {node.Args[0]}")
        };

        return new(facing);
    }

    public override bool Evaluate(GameState gameState) => gameState.Player.Facing == Facing;

    public override string ToString() => $"Facing {Facing.ToString().ToLower()}";
}