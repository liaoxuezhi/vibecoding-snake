using SnakeGame.Models;

namespace SnakeGame.Tests;

public class GridPointTests
{
    [Fact]
    public void Constructor_SetsXAndY()
    {
        var pt = new GridPoint(3, 7);

        Assert.Equal(3, pt.X);
        Assert.Equal(7, pt.Y);
    }

    [Fact]
    public void Constructor_ZeroValues()
    {
        var pt = new GridPoint(0, 0);

        Assert.Equal(0, pt.X);
        Assert.Equal(0, pt.Y);
    }

    [Fact]
    public void Constructor_NegativeValues()
    {
        var pt = new GridPoint(-5, -10);

        Assert.Equal(-5, pt.X);
        Assert.Equal(-10, pt.Y);
    }

    [Fact]
    public void AdditionOperator_AddsCoordinates()
    {
        var a = new GridPoint(2, 3);
        var b = new GridPoint(5, 7);

        var result = a + b;

        Assert.Equal(new GridPoint(7, 10), result);
    }

    [Fact]
    public void AdditionOperator_WithNegativeValues()
    {
        var a = new GridPoint(10, 5);
        var b = new GridPoint(-3, -8);

        var result = a + b;

        Assert.Equal(new GridPoint(7, -3), result);
    }

    [Fact]
    public void Equality_SameCoordinates_AreEqual()
    {
        var a = new GridPoint(4, 9);
        var b = new GridPoint(4, 9);

        Assert.Equal(a, b);
        Assert.True(a == b);
        Assert.False(a != b);
    }

    [Fact]
    public void Equality_DifferentCoordinates_AreNotEqual()
    {
        var a = new GridPoint(4, 9);
        var b = new GridPoint(9, 4);

        Assert.NotEqual(a, b);
        Assert.False(a == b);
        Assert.True(a != b);
    }

    [Fact]
    public void GetHashCode_SameCoordinates_SameHash()
    {
        var a = new GridPoint(15, 20);
        var b = new GridPoint(15, 20);

        Assert.Equal(a.GetHashCode(), b.GetHashCode());
    }

    [Theory]
    [InlineData(0, 0, 0, 0)]
    [InlineData(19, 19, 19, 19)]
    [InlineData(1, 2, 1, 2)]
    [InlineData(-1, -1, -1, -1)]
    public void Equality_TheoryVariants(int x1, int y1, int x2, int y2)
    {
        var a = new GridPoint(x1, y1);
        var b = new GridPoint(x2, y2);

        Assert.Equal(a, b);
    }

    [Fact]
    public void ToString_ReturnsExpectedFormat()
    {
        var pt = new GridPoint(3, 7);
        var str = pt.ToString();

        // record struct 的 ToString 格式: GridPoint { X = 3, Y = 7 }
        Assert.Contains("3", str);
        Assert.Contains("7", str);
    }

    [Fact]
    public void Deconstruct_ReturnsXAndY()
    {
        var pt = new GridPoint(15, 8);
        var (x, y) = pt;

        Assert.Equal(15, x);
        Assert.Equal(8, y);
    }

    [Fact]
    public void AdditionOperator_WithZero()
    {
        var a = new GridPoint(5, 10);
        var zero = new GridPoint(0, 0);

        var result = a + zero;

        Assert.Equal(a, result);
    }

    [Fact]
    public void Equality_ReflexiveProperty()
    {
        var pt = new GridPoint(42, 99);
        Assert.Equal(pt, pt);
        Assert.True(pt.Equals(pt));
    }

    [Fact]
    public void Equality_WithBoxedObject()
    {
        var a = new GridPoint(1, 2);
        object b = new GridPoint(1, 2);
        object c = new GridPoint(3, 4);

        Assert.True(a.Equals(b));
        Assert.False(a.Equals(c));
        Assert.False(a.Equals(null));
        Assert.False(a.Equals("not a GridPoint"));
    }

    [Fact]
    public void Default_GridPoint_IsZeroZero()
    {
        var pt = default(GridPoint);
        Assert.Equal(0, pt.X);
        Assert.Equal(0, pt.Y);
        Assert.Equal(new GridPoint(0, 0), pt);
    }
}
