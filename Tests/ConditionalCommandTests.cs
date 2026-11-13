using App;
using App.commands;
using App.commands.conditions;
using App.game;
using App.programs;

namespace Tests;

public class ConditionalCommandTests
{
    [Fact]
    public void IfExecutesBodyWhenConditionIsTrue()
    {
        GameState gameState = new();
        gameState.Player.Facing = Facing.North;
        If command = new(new IsFacing(Facing.North));
        command.AddChild(new Move(2), typeof(BasicProgram));

        command.Execute(gameState, typeof(BasicProgram));

        Assert.Equal((0, -2), (gameState.Player.X, gameState.Player.Y));
        Assert.Equal(["Move 2"], gameState.Trace);
    }

    [Fact]
    public void IfSkipsBodyWhenConditionIsFalse()
    {
        GameState gameState = new();
        gameState.Player.Facing = Facing.East;
        If command = new(new IsFacing(Facing.North));
        command.AddChild(new Move(2), typeof(BasicProgram));

        command.Execute(gameState, typeof(BasicProgram));

        Assert.Equal((0, 0), (gameState.Player.X, gameState.Player.Y));
        Assert.Empty(gameState.Trace);
    }

    [Fact]
    public void RepeatUntilRunsBodyUntilConditionIsTrue()
    {
        GameState gameState = new();
        gameState.Player.Facing = Facing.South;
        gameState.Player.Move(7);
        RepeatUntil command = new(new ObstacleAhead());
        command.AddChild(new Move(1), typeof(ExpertProgram));

        command.Execute(gameState, typeof(ExpertProgram));

        Assert.Equal(9, gameState.Player.Y);
        Assert.Equal(["Move 1", "Move 1"], gameState.Trace);
    }
}
