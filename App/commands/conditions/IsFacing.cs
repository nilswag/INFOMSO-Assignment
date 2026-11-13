using App.game;

namespace App.commands.conditions;

// Waar als de speler in de opgegeven richting kijkt.
public class IsFacing(Facing facing) : Condition
{
    public Facing Facing { get; } = facing;

    public override bool Evaluate(GameState gameState) => gameState.Player.Facing == Facing;

    public override string ToString() => $"Facing {Facing.ToString().ToLower()}";
}