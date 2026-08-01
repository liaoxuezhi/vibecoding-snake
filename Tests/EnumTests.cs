using SnakeGame.Models;

namespace SnakeGame.Tests;

public class DirectionTests
{
    [Fact]
    public void Direction_HasFourValues()
    {
        var values = Enum.GetValues<Direction>();

        Assert.Equal(4, values.Length);
    }

    [Fact]
    public void Direction_ContainsUp()
    {
        Assert.True(Enum.IsDefined(typeof(Direction), Direction.Up));
    }

    [Fact]
    public void Direction_ContainsDown()
    {
        Assert.True(Enum.IsDefined(typeof(Direction), Direction.Down));
    }

    [Fact]
    public void Direction_ContainsLeft()
    {
        Assert.True(Enum.IsDefined(typeof(Direction), Direction.Left));
    }

    [Fact]
    public void Direction_ContainsRight()
    {
        Assert.True(Enum.IsDefined(typeof(Direction), Direction.Right));
    }

    [Theory]
    [InlineData(Direction.Up, 0)]
    [InlineData(Direction.Down, 1)]
    [InlineData(Direction.Left, 2)]
    [InlineData(Direction.Right, 3)]
    public void Direction_HasExpectedIntValues(Direction dir, int expected)
    {
        Assert.Equal(expected, (int)dir);
    }

    [Theory]
    [InlineData(Direction.Up, "Up")]
    [InlineData(Direction.Down, "Down")]
    [InlineData(Direction.Left, "Left")]
    [InlineData(Direction.Right, "Right")]
    public void Direction_ToString_ReturnsName(Direction dir, string expected)
    {
        Assert.Equal(expected, dir.ToString());
    }

    [Theory]
    [InlineData("Up", Direction.Up)]
    [InlineData("Down", Direction.Down)]
    [InlineData("Left", Direction.Left)]
    [InlineData("Right", Direction.Right)]
    public void Direction_Parse_FromString(string name, Direction expected)
    {
        Assert.Equal(expected, Enum.Parse<Direction>(name));
    }
}

public class GameStateTests
{
    [Fact]
    public void GameState_HasFourValues()
    {
        var values = Enum.GetValues<GameState>();

        Assert.Equal(4, values.Length);
    }

    [Theory]
    [InlineData(GameState.Ready, 0)]
    [InlineData(GameState.Playing, 1)]
    [InlineData(GameState.Paused, 2)]
    [InlineData(GameState.GameOver, 3)]
    public void GameState_HasExpectedIntValues(GameState state, int expected)
    {
        Assert.Equal(expected, (int)state);
    }

    [Theory]
    [InlineData(GameState.Ready, "Ready")]
    [InlineData(GameState.Playing, "Playing")]
    [InlineData(GameState.Paused, "Paused")]
    [InlineData(GameState.GameOver, "GameOver")]
    public void GameState_ToString_ReturnsName(GameState state, string expected)
    {
        Assert.Equal(expected, state.ToString());
    }

    [Fact]
    public void GameState_AllValues_AreDistinct()
    {
        var values = Enum.GetValues<GameState>();
        var distinct = values.Distinct().ToArray();
        Assert.Equal(values.Length, distinct.Length);
    }
}
