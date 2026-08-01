using System;

namespace SnakeGame.Models;

/// <summary>
/// 网格坐标点
/// </summary>
public readonly record struct GridPoint(int X, int Y)
{
    public static GridPoint operator +(GridPoint a, GridPoint b) => new(a.X + b.X, a.Y + b.Y);
}
