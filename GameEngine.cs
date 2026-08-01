using System;
using System.Collections.Generic;
using SnakeGame.Models;

namespace SnakeGame;

/// <summary>
/// 贪吃蛇游戏核心引擎
/// </summary>
public class GameEngine
{
    // 网格尺寸
    public const int GridWidth = 20;
    public const int GridHeight = 20;
    public const int CellSize = 25; // 每个格子像素大小

    private readonly Random _random = new();

    /// <summary>蛇身体坐标列表，第一个元素是蛇头</summary>
    public LinkedList<GridPoint> Snake { get; private set; } = new();

    /// <summary>食物坐标</summary>
    public GridPoint Food { get; private set; }

    /// <summary>当前方向</summary>
    public Direction CurrentDirection { get; private set; } = Direction.Right;

    /// <summary>待处理的方向（防止同一帧内多次转向导致掉头）</summary>
    private Direction _nextDirection = Direction.Right;

    /// <summary>当前得分</summary>
    public int Score { get; private set; }

    /// <summary>游戏状态</summary>
    public GameState State { get; private set; } = GameState.Ready;

    /// <summary>初始化/重置游戏</summary>
    public void Reset()
    {
        Snake.Clear();

        // 蛇初始位置：网格中央，长度3，朝右
        int startX = GridWidth / 2;
        int startY = GridHeight / 2;
        var start = new GridPoint(startX, startY);
        Snake.AddFirst(start);                                 // 蛇头
        Snake.AddLast(new GridPoint(startX - 1, startY));
        Snake.AddLast(new GridPoint(startX - 2, startY));

        CurrentDirection = Direction.Right;
        _nextDirection = Direction.Right;
        Score = 0;
        State = GameState.Ready;

        SpawnFood();
    }

    /// <summary>开始游戏</summary>
    public void Start()
    {
        if (State == GameState.Ready || State == GameState.GameOver)
        {
            if (State == GameState.GameOver) Reset();
            State = GameState.Playing;
        }
    }

    /// <summary>暂停/继续切换</summary>
    public void TogglePause()
    {
        if (State == GameState.Playing)
            State = GameState.Paused;
        else if (State == GameState.Paused)
            State = GameState.Playing;
    }

    /// <summary>
    /// 尝试改变方向（不允许180度掉头）
    /// </summary>
    public void TryChangeDirection(Direction newDirection)
    {
        // 防止掉头：上不能直接变下，左不能直接变右
        bool isOpposite = (CurrentDirection == Direction.Up && newDirection == Direction.Down)
                       || (CurrentDirection == Direction.Down && newDirection == Direction.Up)
                       || (CurrentDirection == Direction.Left && newDirection == Direction.Right)
                       || (CurrentDirection == Direction.Right && newDirection == Direction.Left);

        if (!isOpposite)
            _nextDirection = newDirection;
    }

    /// <summary>
    /// 游戏推进一帧（移动蛇一步）
    /// </summary>
    /// <returns>true 表示游戏继续，false 表示游戏结束</returns>
    public bool Tick()
    {
        if (State != GameState.Playing)
            return true;

        CurrentDirection = _nextDirection;

        // 计算蛇头新位置
        var head = Snake.First!.Value;
        var newHead = CurrentDirection switch
        {
            Direction.Up    => new GridPoint(head.X, head.Y - 1),
            Direction.Down  => new GridPoint(head.X, head.Y + 1),
            Direction.Left  => new GridPoint(head.X - 1, head.Y),
            Direction.Right => new GridPoint(head.X + 1, head.Y),
            _ => head
        };

        // 穿越边界：蛇头超出边界时从对面出现
        int newX = ((newHead.X % GridWidth) + GridWidth) % GridWidth;
        int newY = ((newHead.Y % GridHeight) + GridHeight) % GridHeight;
        newHead = new GridPoint(newX, newY);

        // 碰撞检测：撞自身（检查除尾部以外的所有身体节段）
        var node = Snake.First;
        while (node != null)
        {
            if (node.Value == newHead)
            {
                State = GameState.GameOver;
                return false;
            }
            // 不检查尾部（尾部会移走）
            if (node.Next == null) break;
            node = node.Next;
        }

        // 移动蛇：头部延伸
        Snake.AddFirst(newHead);

        // 判断是否吃到食物
        if (newHead == Food)
        {
            Score += 10;
            SpawnFood();
            // 吃到食物不移除尾部（蛇变长）
        }
        else
        {
            // 没吃到食物，移除尾部（蛇保持长度）
            Snake.RemoveLast();
        }

        return true;
    }

    /// <summary>在随机位置生成食物（不与蛇身重叠）</summary>
    private void SpawnFood()
    {
        // 收集所有可用位置
        var occupied = new HashSet<GridPoint>(Snake);
        var available = new List<GridPoint>();

        for (int x = 0; x < GridWidth; x++)
        {
            for (int y = 0; y < GridHeight; y++)
            {
                var pt = new GridPoint(x, y);
                if (!occupied.Contains(pt))
                    available.Add(pt);
            }
        }

        if (available.Count == 0)
        {
            // 蛇填满了整个网格，理论上玩家已经赢了
            State = GameState.GameOver;
            return;
        }

        Food = available[_random.Next(available.Count)];
    }
}
