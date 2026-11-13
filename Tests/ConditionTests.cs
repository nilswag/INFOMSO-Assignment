using App;
using App.commands.conditions;
using App.game;
using App.parsing;

namespace Tests;

public class ConditionTests
{
    [Theory]
    [InlineData(Facing.North, 0, 0, true)]
    [InlineData(Facing.East, 9, 0, true)]
    [InlineData(Facing.South, 0, 9, true)]
    [InlineData(Facing.West, 0, 0, true)]
    [InlineData(Facing.East, 4, 4, false)]
    public void ObstacleAheadDetectsLevelBoundaries(
        Facing facing, int x, int y, bool expected)
    {
        GameState gameState = new();
        gameState.Player.Facing = Facing.East;
        gameState.Player.Move(x);
        gameState.Player.Facing = Facing.South;
        gameState.Player.Move(y);
        gameState.Player.Facing = facing;

        Assert.Equal(expected, new ObstacleAhead().Evaluate(gameState));
    }

    [Fact]
    public void IsFacingAndLogicalConditionsEvaluatePlayerDirection()
    {
        GameState gameState = new();
        gameState.Player.Facing = Facing.East;

        Condition condition = new And(
            new IsFacing(Facing.East),
            new Not(new IsFacing(Facing.North)));

        Assert.True(condition.Evaluate(gameState));
        Assert.False(new Or(
            new IsFacing(Facing.North),
            new IsFacing(Facing.South)).Evaluate(gameState));
    }

    [Fact]
    public void ConditionParserBuildsLogicalExpressions()
    {
        Condition condition = ConditionParser.ParseCondition("obstacleahead or not obstacleahead");
        GameState gameState = new();

        Assert.True(condition.Evaluate(gameState));
        Assert.Equal("ObstacleAhead or Not ObstacleAhead", condition.ToString());
    }
}
