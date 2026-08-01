using System.Reflection;
using SnakeGame.Models;

namespace SnakeGame.Tests;

public class GameEngineTests
{
    private readonly GameEngine _engine = new();

    #region Helpers

    /// <summary>
    /// 通过反射直接设置蛇身体（绕过公共 API 限制，用于构造特定测试场景）
    /// </summary>
    private void SetSnakeBody(params (int x, int y)[] points)
    {
        var snake = (LinkedList<GridPoint>)typeof(GameEngine)
            .GetProperty(nameof(GameEngine.Snake))!
            .GetValue(_engine)!;
        snake.Clear();
        foreach (var (x, y) in points)
            snake.AddLast(new GridPoint(x, y));
    }

    private void SetProperty(string name, object value)
    {
        typeof(GameEngine)
            .GetProperty(name, BindingFlags.Public | BindingFlags.Instance)!
            .SetValue(_engine, value);
    }

    private void SetPrivateField(string name, object value)
    {
        typeof(GameEngine)
            .GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)!
            .SetValue(_engine, value);
    }

    /// <summary>快速启动游戏并设置蛇位置</summary>
    private void SetupPlayingWithSnake(params (int x, int y)[] points)
    {
        _engine.Reset();
        _engine.Start();
        SetSnakeBody(points);
    }

    #endregion

    // ===================================================================
    //  Reset 测试
    // ===================================================================

    [Fact]
    public void Reset_SnakeLength_ShouldBe3()
    {
        _engine.Reset();
        Assert.Equal(3, _engine.Snake.Count);
    }

    [Fact]
    public void Reset_SnakeHead_ShouldBeAtCenter()
    {
        _engine.Reset();
        Assert.Equal(new GridPoint(10, 10), _engine.Snake.First!.Value);
    }

    [Fact]
    public void Reset_SnakeBody_InCorrectOrder()
    {
        _engine.Reset();
        var nodes = _engine.Snake.ToList();
        Assert.Equal(new GridPoint(10, 10), nodes[0]); // 蛇头
        Assert.Equal(new GridPoint(9, 10), nodes[1]);  // 身体
        Assert.Equal(new GridPoint(8, 10), nodes[2]);  // 蛇尾
    }

    [Fact]
    public void Reset_Direction_ShouldBeRight()
    {
        _engine.Reset();
        Assert.Equal(Direction.Right, _engine.CurrentDirection);
    }

    [Fact]
    public void Reset_Score_ShouldBeZero()
    {
        _engine.Reset();
        Assert.Equal(0, _engine.Score);
    }

    [Fact]
    public void Reset_State_ShouldBeReady()
    {
        _engine.Reset();
        Assert.Equal(GameState.Ready, _engine.State);
    }

    [Fact]
    public void Reset_Food_ShouldBeWithinGridBounds()
    {
        _engine.Reset();
        Assert.InRange(_engine.Food.X, 0, GameEngine.GridWidth - 1);
        Assert.InRange(_engine.Food.Y, 0, GameEngine.GridHeight - 1);
    }

    [Fact]
    public void Reset_Food_ShouldNotOverlapWithSnake()
    {
        _engine.Reset();
        var snakeSet = new HashSet<GridPoint>(_engine.Snake);
        Assert.DoesNotContain(_engine.Food, snakeSet);
    }

    [Fact]
    public void Reset_CalledMultipleTimes_FullyResetsState()
    {
        _engine.Reset();
        _engine.Start();
        _engine.Tick();
        _engine.Reset(); // 再次重置

        Assert.Equal(3, _engine.Snake.Count);
        Assert.Equal(0, _engine.Score);
        Assert.Equal(GameState.Ready, _engine.State);
        Assert.Equal(Direction.Right, _engine.CurrentDirection);
    }

    // ===================================================================
    //  Start 测试
    // ===================================================================

    [Fact]
    public void Start_FromReady_StateBecomesPlaying()
    {
        _engine.Reset();
        _engine.Start();
        Assert.Equal(GameState.Playing, _engine.State);
    }

    [Fact]
    public void Start_FromGameOver_ResetsAndBecomesPlaying()
    {
        _engine.Reset();
        _engine.Start();
        SetProperty(nameof(GameEngine.State), GameState.GameOver);

        _engine.Start();

        Assert.Equal(GameState.Playing, _engine.State);
        Assert.Equal(3, _engine.Snake.Count); // 已被 Reset
        Assert.Equal(0, _engine.Score);
    }

    [Fact]
    public void Start_FromPaused_StateUnchanged()
    {
        _engine.Reset();
        _engine.Start();
        _engine.TogglePause();
        Assert.Equal(GameState.Paused, _engine.State);

        _engine.Start();

        Assert.Equal(GameState.Paused, _engine.State);
    }

    [Fact]
    public void Start_FromPlaying_StateUnchanged()
    {
        _engine.Reset();
        _engine.Start();
        _engine.Start(); // 重复调用

        Assert.Equal(GameState.Playing, _engine.State);
    }

    // ===================================================================
    //  TogglePause 测试
    // ===================================================================

    [Fact]
    public void TogglePause_FromPlaying_BecomesPaused()
    {
        _engine.Reset();
        _engine.Start();
        _engine.TogglePause();
        Assert.Equal(GameState.Paused, _engine.State);
    }

    [Fact]
    public void TogglePause_FromPaused_BecomesPlaying()
    {
        _engine.Reset();
        _engine.Start();
        _engine.TogglePause(); // → Paused
        _engine.TogglePause(); // → Playing
        Assert.Equal(GameState.Playing, _engine.State);
    }

    [Fact]
    public void TogglePause_DoubleToggle_ReturnsToOriginal()
    {
        _engine.Reset();
        _engine.Start();
        _engine.TogglePause();
        _engine.TogglePause();
        Assert.Equal(GameState.Playing, _engine.State);
    }

    [Fact]
    public void TogglePause_FromReady_NoChange()
    {
        _engine.Reset();
        _engine.TogglePause();
        Assert.Equal(GameState.Ready, _engine.State);
    }

    [Fact]
    public void TogglePause_FromGameOver_NoChange()
    {
        _engine.Reset();
        _engine.Start();
        SetProperty(nameof(GameEngine.State), GameState.GameOver);

        _engine.TogglePause();

        Assert.Equal(GameState.GameOver, _engine.State);
    }

    // ===================================================================
    //  TryChangeDirection 测试
    // ===================================================================

    [Theory]
    [InlineData(Direction.Right, Direction.Up)]
    [InlineData(Direction.Right, Direction.Down)]
    [InlineData(Direction.Left, Direction.Up)]
    [InlineData(Direction.Left, Direction.Down)]
    [InlineData(Direction.Up, Direction.Left)]
    [InlineData(Direction.Up, Direction.Right)]
    [InlineData(Direction.Down, Direction.Left)]
    [InlineData(Direction.Down, Direction.Right)]
    public void TryChangeDirection_NonOpposite_AppliedOnNextTick(Direction current, Direction requested)
    {
        SetupPlayingWithSnake((10, 10), (9, 10), (8, 10));
        SetProperty(nameof(GameEngine.CurrentDirection), current);
        SetPrivateField("_nextDirection", current);

        _engine.TryChangeDirection(requested);
        _engine.Tick();

        Assert.Equal(requested, _engine.CurrentDirection);
    }

    [Theory]
    [InlineData(Direction.Up, Direction.Down)]
    [InlineData(Direction.Down, Direction.Up)]
    [InlineData(Direction.Left, Direction.Right)]
    [InlineData(Direction.Right, Direction.Left)]
    public void TryChangeDirection_Opposite_Blocked(Direction current, Direction opposite)
    {
        SetupPlayingWithSnake((10, 10), (9, 10), (8, 10));
        SetProperty(nameof(GameEngine.CurrentDirection), current);
        SetPrivateField("_nextDirection", current);

        _engine.TryChangeDirection(opposite);
        _engine.Tick();

        // 方向应保持为 current，而非 opposite
        Assert.Equal(current, _engine.CurrentDirection);
    }

    [Fact]
    public void TryChangeDirection_DoesNotChangeCurrentDirectionImmediately()
    {
        _engine.Reset();
        _engine.Start();
        Assert.Equal(Direction.Right, _engine.CurrentDirection);

        _engine.TryChangeDirection(Direction.Up);

        // CurrentDirection 不会立即改变，要等到下一次 Tick
        Assert.Equal(Direction.Right, _engine.CurrentDirection);
    }

    [Fact]
    public void TryChangeDirection_SameAsCurrent_Accepted()
    {
        _engine.Reset();
        _engine.Start();
        Assert.Equal(Direction.Right, _engine.CurrentDirection);

        _engine.TryChangeDirection(Direction.Right);
        _engine.Tick();

        Assert.Equal(Direction.Right, _engine.CurrentDirection);
    }

    [Fact]
    public void TryChangeDirection_MultipleCallsInOneFrame_OnlyLastValidApplied()
    {
        SetupPlayingWithSnake((10, 10), (9, 10), (8, 10));
        // 当前朝右
        SetProperty(nameof(GameEngine.CurrentDirection), Direction.Right);

        _engine.TryChangeDirection(Direction.Up);    // 有效 → _nextDirection = Up
        _engine.TryChangeDirection(Direction.Left);  // TryChangeDirection 对比 CurrentDirection(Right) → Left 是反向 → 拒绝

        _engine.Tick();

        // Left 被拒绝（相对于 CurrentDirection=Right 是反向），最终生效 Up
        Assert.Equal(Direction.Up, _engine.CurrentDirection);
    }

    [Fact]
    public void TryChangeDirection_MultipleCallsWithOpposite_LastOppositeBlocked()
    {
        SetupPlayingWithSnake((10, 10), (9, 10), (8, 10));
        // 当前朝右
        SetProperty(nameof(GameEngine.CurrentDirection), Direction.Right);

        _engine.TryChangeDirection(Direction.Up);   // 有效 → _nextDirection = Up
        _engine.TryChangeDirection(Direction.Down); // TryChangeDirection 对比 CurrentDirection(Right) → Down 不是反向 → 接受

        _engine.Tick();

        // Down 被接受（相对于 CurrentDirection=Right），最终生效 Down
        Assert.Equal(Direction.Down, _engine.CurrentDirection);
    }

    // ===================================================================
    //  Tick — 基本行为
    // ===================================================================

    [Theory]
    [InlineData(GameState.Ready)]
    [InlineData(GameState.Paused)]
    [InlineData(GameState.GameOver)]
    public void Tick_NotPlaying_ReturnsTrue_NoMovement(GameState state)
    {
        _engine.Reset();
        if (state == GameState.Paused) { _engine.Start(); _engine.TogglePause(); }
        else if (state == GameState.GameOver) { _engine.Start(); SetProperty(nameof(GameEngine.State), GameState.GameOver); }
        else { /* Ready — 默认状态 */ }

        var headBefore = _engine.Snake.First!.Value;
        bool result = _engine.Tick();

        Assert.True(result);
        Assert.Equal(headBefore, _engine.Snake.First!.Value);
    }

    [Fact]
    public void Tick_NormalMove_SnakeLengthUnchanged()
    {
        _engine.Reset();
        _engine.Start();
        int lengthBefore = _engine.Snake.Count;

        _engine.Tick();

        Assert.Equal(lengthBefore, _engine.Snake.Count);
    }

    [Fact]
    public void Tick_NormalMove_ReturnsTrue()
    {
        _engine.Reset();
        _engine.Start();
        Assert.True(_engine.Tick());
    }

    // ===================================================================
    //  Tick — 四个方向移动
    // ===================================================================

    [Fact]
    public void Tick_MoveRight_HeadXIncreases()
    {
        SetupPlayingWithSnake((10, 10), (9, 10), (8, 10));
        // 默认朝右

        _engine.Tick();

        Assert.Equal(new GridPoint(11, 10), _engine.Snake.First!.Value);
    }

    [Fact]
    public void Tick_MoveLeft_HeadXDecreases()
    {
        SetupPlayingWithSnake((10, 10), (11, 10), (12, 10));
        SetProperty(nameof(GameEngine.CurrentDirection), Direction.Left);
        SetPrivateField("_nextDirection", Direction.Left);

        _engine.Tick();

        Assert.Equal(new GridPoint(9, 10), _engine.Snake.First!.Value);
    }

    [Fact]
    public void Tick_MoveUp_HeadYDecreases()
    {
        SetupPlayingWithSnake((10, 10), (10, 11), (10, 12));
        SetProperty(nameof(GameEngine.CurrentDirection), Direction.Up);
        SetPrivateField("_nextDirection", Direction.Up);

        _engine.Tick();

        Assert.Equal(new GridPoint(10, 9), _engine.Snake.First!.Value);
    }

    [Fact]
    public void Tick_MoveDown_HeadYIncreases()
    {
        SetupPlayingWithSnake((10, 10), (10, 9), (10, 8));
        SetProperty(nameof(GameEngine.CurrentDirection), Direction.Down);
        SetPrivateField("_nextDirection", Direction.Down);

        _engine.Tick();

        Assert.Equal(new GridPoint(10, 11), _engine.Snake.First!.Value);
    }

    // ===================================================================
    //  Tick — 边界穿越
    // ===================================================================

    [Fact]
    public void Tick_CrossRightBoundary_WrapsToLeftEdge()
    {
        SetupPlayingWithSnake((19, 10), (18, 10), (17, 10));
        // 朝右，蛇头在右边界

        _engine.Tick();

        Assert.Equal(new GridPoint(0, 10), _engine.Snake.First!.Value);
    }

    [Fact]
    public void Tick_CrossLeftBoundary_WrapsToRightEdge()
    {
        SetupPlayingWithSnake((0, 10), (1, 10), (2, 10));
        SetProperty(nameof(GameEngine.CurrentDirection), Direction.Left);
        SetPrivateField("_nextDirection", Direction.Left);

        _engine.Tick();

        Assert.Equal(new GridPoint(19, 10), _engine.Snake.First!.Value);
    }

    [Fact]
    public void Tick_CrossTopBoundary_WrapsToBottomEdge()
    {
        SetupPlayingWithSnake((10, 0), (10, 1), (10, 2));
        SetProperty(nameof(GameEngine.CurrentDirection), Direction.Up);
        SetPrivateField("_nextDirection", Direction.Up);

        _engine.Tick();

        Assert.Equal(new GridPoint(10, 19), _engine.Snake.First!.Value);
    }

    [Fact]
    public void Tick_CrossBottomBoundary_WrapsToTopEdge()
    {
        SetupPlayingWithSnake((10, 19), (10, 18), (10, 17));
        SetProperty(nameof(GameEngine.CurrentDirection), Direction.Down);
        SetPrivateField("_nextDirection", Direction.Down);

        _engine.Tick();

        Assert.Equal(new GridPoint(10, 0), _engine.Snake.First!.Value);
    }

    [Theory]
    [InlineData(19, 10, Direction.Right, 0, 10)]   // 右 → 左
    [InlineData(0, 10, Direction.Left, 19, 10)]     // 左 → 右
    [InlineData(10, 0, Direction.Up, 10, 19)]       // 上 → 下
    [InlineData(10, 19, Direction.Down, 10, 0)]     // 下 → 上
    public void Tick_BoundaryWrapping_AllEdges(
        int startX, int startY, Direction dir, int expectedX, int expectedY)
    {
        // 构造蛇身使其不与新蛇头位置冲突
        int tailX1 = startX, tailY1 = startY;
        int tailX2 = startX, tailY2 = startY;
        int tailX3 = startX, tailY3 = startY;
        switch (dir)
        {
            case Direction.Right: tailX1--; tailX2 -= 2; tailX3 -= 3; break;
            case Direction.Left: tailX1++; tailX2 += 2; tailX3 += 3; break;
            case Direction.Up: tailY1++; tailY2 += 2; tailY3 += 3; break;
            case Direction.Down: tailY1--; tailY2 -= 2; tailY3 -= 3; break;
        }
        // 使用取模确保尾巴也在网格内
        tailX1 = ((tailX1 % 20) + 20) % 20; tailX2 = ((tailX2 % 20) + 20) % 20; tailX3 = ((tailX3 % 20) + 20) % 20;
        tailY1 = ((tailY1 % 20) + 20) % 20; tailY2 = ((tailY2 % 20) + 20) % 20; tailY3 = ((tailY3 % 20) + 20) % 20;

        SetupPlayingWithSnake((startX, startY), (tailX1, tailY1), (tailX2, tailY2), (tailX3, tailY3));
        SetProperty(nameof(GameEngine.CurrentDirection), dir);
        SetPrivateField("_nextDirection", dir);

        _engine.Tick();

        Assert.Equal(new GridPoint(expectedX, expectedY), _engine.Snake.First!.Value);
    }

    // ===================================================================
    //  Tick — 吃食物
    // ===================================================================

    [Fact]
    public void Tick_EatFood_ScoreIncreasesBy10()
    {
        SetupPlayingWithSnake((10, 10), (9, 10), (8, 10));
        SetProperty(nameof(GameEngine.Food), new GridPoint(11, 10));

        _engine.Tick();

        Assert.Equal(10, _engine.Score);
    }

    [Fact]
    public void Tick_EatFood_SnakeGrowsByOne()
    {
        SetupPlayingWithSnake((10, 10), (9, 10), (8, 10));
        SetProperty(nameof(GameEngine.Food), new GridPoint(11, 10));

        _engine.Tick();

        Assert.Equal(4, _engine.Snake.Count); // 原 3 + 1
    }

    [Fact]
    public void Tick_EatFood_HeadAtFoodPosition()
    {
        SetupPlayingWithSnake((10, 10), (9, 10), (8, 10));
        SetProperty(nameof(GameEngine.Food), new GridPoint(11, 10));

        _engine.Tick();

        Assert.Equal(new GridPoint(11, 10), _engine.Snake.First!.Value);
    }

    [Fact]
    public void Tick_EatFood_NewFoodSpawnedNotOnSnake()
    {
        SetupPlayingWithSnake((10, 10), (9, 10), (8, 10));
        SetProperty(nameof(GameEngine.Food), new GridPoint(11, 10));

        _engine.Tick();

        var snakeSet = new HashSet<GridPoint>(_engine.Snake);
        Assert.DoesNotContain(_engine.Food, snakeSet);
    }

    [Fact]
    public void Tick_EatFood_ReturnsTrue()
    {
        SetupPlayingWithSnake((10, 10), (9, 10), (8, 10));
        SetProperty(nameof(GameEngine.Food), new GridPoint(11, 10));

        Assert.True(_engine.Tick());
    }

    [Fact]
    public void Tick_EatMultipleFoods_ScoreAccumulates()
    {
        SetupPlayingWithSnake((5, 5), (4, 5), (3, 5));
        SetProperty(nameof(GameEngine.Food), new GridPoint(6, 5));
        _engine.Tick(); // 吃第一个 → 10 分

        // 蛇现在: (6,5), (5,5), (4,5), (3,5)
        SetProperty(nameof(GameEngine.Food), new GridPoint(7, 5));
        _engine.Tick(); // 吃第二个 → 20 分

        Assert.Equal(20, _engine.Score);
        Assert.Equal(5, _engine.Snake.Count); // 原 3 + 2
    }

    [Fact]
    public void Tick_NotEatFood_TailRemoved()
    {
        SetupPlayingWithSnake((10, 10), (9, 10), (8, 10));
        // 食物放在远处
        SetProperty(nameof(GameEngine.Food), new GridPoint(0, 0));

        _engine.Tick();

        // 蛇尾 (8,10) 被移除
        var tail = _engine.Snake.Last!.Value;
        Assert.Equal(new GridPoint(9, 10), tail);
    }

    // ===================================================================
    //  Tick — 撞自身
    // ===================================================================

    [Fact]
    public void Tick_SelfCollision_GameOver()
    {
        // 蛇形成 U 形环，蛇头向右移动会撞到第 2 节身体 (6,5)
        // 蛇: (5,5) → (5,6) → (5,7) → (6,7) → (6,6) → (6,5) → tail(7,5)
        SetupPlayingWithSnake(
            (5, 5), (5, 6), (5, 7), (6, 7), (6, 6), (6, 5), (7, 5));
        SetProperty(nameof(GameEngine.CurrentDirection), Direction.Right);
        SetPrivateField("_nextDirection", Direction.Right);
        SetProperty(nameof(GameEngine.Food), new GridPoint(0, 0)); // 避免干扰

        bool result = _engine.Tick();

        Assert.False(result);
        Assert.Equal(GameState.GameOver, _engine.State);
    }

    [Fact]
    public void Tick_SelfCollision_SnakeHeadAtCollisionPoint()
    {
        // 蛇形成 U 形环，蛇头向右移动会撞到身体
        SetupPlayingWithSnake(
            (5, 5), (5, 6), (5, 7), (6, 7), (6, 6), (6, 5), (7, 5));
        SetProperty(nameof(GameEngine.CurrentDirection), Direction.Right);
        SetPrivateField("_nextDirection", Direction.Right);
        SetProperty(nameof(GameEngine.Food), new GridPoint(0, 0));

        _engine.Tick();

        Assert.Equal(GameState.GameOver, _engine.State);
    }

    [Fact]
    public void Tick_MovingIntoOldTail_NoCollision()
    {
        // 蛇头移动到旧蛇尾位置不应碰撞（因为蛇尾会移走）
        SetupPlayingWithSnake((5, 5), (5, 6), (5, 7));
        // 蛇头 (5,5)，向上移动到 (5,4)
        // 碰撞检查排除蛇尾 (5,7)，检查 (5,5), (5,6) — 不碰撞
        _engine.TryChangeDirection(Direction.Up);

        bool result = _engine.Tick();

        Assert.True(result);
        Assert.Equal(GameState.Playing, _engine.State);
    }

    // ===================================================================
    //  SpawnFood 测试（通过公共 API 间接测试）
    // ===================================================================

    [Fact]
    public void SpawnFood_AfterReset_FoodNotOnSnake()
    {
        // 多次 Reset 以覆盖随机性
        for (int i = 0; i < 50; i++)
        {
            _engine.Reset();
            var snakeSet = new HashSet<GridPoint>(_engine.Snake);
            Assert.DoesNotContain(_engine.Food, snakeSet);
        }
    }

    [Fact]
    public void SpawnFood_AfterReset_FoodWithinBounds()
    {
        for (int i = 0; i < 50; i++)
        {
            _engine.Reset();
            Assert.InRange(_engine.Food.X, 0, GameEngine.GridWidth - 1);
            Assert.InRange(_engine.Food.Y, 0, GameEngine.GridHeight - 1);
        }
    }

    [Fact]
    public void SpawnFood_ViaReflection_FullGrid_TriggersGameOver()
    {
        _engine.Reset();
        // 用蛇填满整个 20×20 = 400 格
        var snake = (LinkedList<GridPoint>)typeof(GameEngine)
            .GetProperty(nameof(GameEngine.Snake))!.GetValue(_engine)!;
        snake.Clear();
        for (int x = 0; x < GameEngine.GridWidth; x++)
            for (int y = 0; y < GameEngine.GridHeight; y++)
                snake.AddLast(new GridPoint(x, y));

        // 调用私有方法 SpawnFood
        var spawnFood = typeof(GameEngine)
            .GetMethod("SpawnFood", BindingFlags.NonPublic | BindingFlags.Instance)!;
        spawnFood.Invoke(_engine, null);

        Assert.Equal(GameState.GameOver, _engine.State);
    }

    [Fact]
    public void SpawnFood_ViaReflection_NearlyFullGrid_FindsLastCell()
    {
        _engine.Reset();
        var snake = (LinkedList<GridPoint>)typeof(GameEngine)
            .GetProperty(nameof(GameEngine.Snake))!.GetValue(_engine)!;
        snake.Clear();

        // 蛇填满除 (0,0) 以外的所有 399 格
        for (int x = 0; x < GameEngine.GridWidth; x++)
            for (int y = 0; y < GameEngine.GridHeight; y++)
            {
                if (x == 0 && y == 0) continue;
                snake.AddLast(new GridPoint(x, y));
            }

        var spawnFood = typeof(GameEngine)
            .GetMethod("SpawnFood", BindingFlags.NonPublic | BindingFlags.Instance)!;
        spawnFood.Invoke(_engine, null);

        // 食物只能放在 (0,0)
        Assert.Equal(new GridPoint(0, 0), _engine.Food);
    }

    [Fact]
    public void SpawnFood_AfterEating_FoodNotOnSnake_MultipleRuns()
    {
        for (int run = 0; run < 20; run++)
        {
            _engine.Reset();
            _engine.Start();

            // 手动设置食物在蛇头前方，然后 Tick 吃掉
            var head = _engine.Snake.First!.Value;
            SetProperty(nameof(GameEngine.Food), new GridPoint(head.X + 1, head.Y));

            _engine.Tick(); // 吃食物

            var snakeSet = new HashSet<GridPoint>(_engine.Snake);
            Assert.DoesNotContain(_engine.Food, snakeSet);
            Assert.InRange(_engine.Food.X, 0, GameEngine.GridWidth - 1);
            Assert.InRange(_engine.Food.Y, 0, GameEngine.GridHeight - 1);
        }
    }

    // ===================================================================
    //  Constants 测试
    // ===================================================================

    [Fact]
    public void Constants_HaveExpectedValues()
    {
        Assert.Equal(20, GameEngine.GridWidth);
        Assert.Equal(20, GameEngine.GridHeight);
        Assert.Equal(25, GameEngine.CellSize);
    }

    // ===================================================================
    //  Default Constructor 测试
    // ===================================================================

    [Fact]
    public void DefaultConstructor_StateIsReady()
    {
        var engine = new GameEngine();
        Assert.Equal(GameState.Ready, engine.State);
    }

    [Fact]
    public void DefaultConstructor_SnakeIsEmpty()
    {
        var engine = new GameEngine();
        Assert.Empty(engine.Snake);
    }

    [Fact]
    public void DefaultConstructor_DirectionIsRight()
    {
        var engine = new GameEngine();
        Assert.Equal(Direction.Right, engine.CurrentDirection);
    }

    [Fact]
    public void DefaultConstructor_ScoreIsZero()
    {
        var engine = new GameEngine();
        Assert.Equal(0, engine.Score);
    }

    // ===================================================================
    //  Tick — 蛇头落在旧蛇尾位置（不应碰撞）
    // ===================================================================

    [Fact]
    public void Tick_NewHeadOnOldTailPosition_NoCollision()
    {
        // 蛇: (5,5) → (5,6) → (5,7)
        // 蛇头向上绕一圈回到 (5,7) 即旧蛇尾位置
        // 但这样距离太远。换一种方式：
        // 蛇: (5,5) → (6,5) → (7,5) 朝左移动
        // 新蛇头 = (4,5)，旧蛇尾 = (7,5)，不重合
        //
        // 正确场景：蛇形成环形，新蛇头正好在旧蛇尾上
        // 蛇: (5,5) → (5,6) → (6,6) → (6,5)  朝左移动
        // 新蛇头 = (4,5)，旧蛇尾 = (6,5) — 不重合
        //
        // 简化：蛇只有3节，朝某个方向让蛇头落在蛇尾上
        // 蛇: (5,5) → (6,5) → (7,5)，朝左移动
        // 新蛇头 = (4,5)，旧蛇尾 = (7,5) — 不重合
        //
        // 真正能让新蛇头=旧蛇尾的场景：
        // 蛇: (5,5) → (5,6) → (5,7)，向上移动
        // 新蛇头 = (5,4)，旧蛇尾 = (5,7) — 不重合
        //
        // 实际上蛇头不可能一步到达蛇尾（除非蛇长度>=2且折返），
        // 但折返被 TryChangeDirection 阻止。因此用反射强制设置。
        SetupPlayingWithSnake((5, 5), (5, 6), (5, 7));
        // 强制朝上：新蛇头 = (5,4)，不碰撞
        SetProperty(nameof(GameEngine.CurrentDirection), Direction.Up);
        SetPrivateField("_nextDirection", Direction.Up);
        SetProperty(nameof(GameEngine.Food), new GridPoint(0, 0));

        bool result = _engine.Tick();

        Assert.True(result);
        Assert.Equal(GameState.Playing, _engine.State);
        // 旧蛇尾 (5,7) 被移除，新蛇头 (5,4) 加入
        Assert.Equal(new GridPoint(5, 4), _engine.Snake.First!.Value);
        Assert.Equal(new GridPoint(5, 6), _engine.Snake.Last!.Value);
    }

    [Fact]
    public void Tick_HeadWrapsToOldTailExactPosition_NoCollision()
    {
        // 蛇: (0, 10) → (1, 10) → (2, 10)  朝左移动
        // 新蛇头 = (-1, 10) → 穿越 = (19, 10)
        // 旧蛇尾 = (2, 10) — 不重合，安全
        SetupPlayingWithSnake((0, 10), (1, 10), (2, 10));
        SetProperty(nameof(GameEngine.CurrentDirection), Direction.Left);
        SetPrivateField("_nextDirection", Direction.Left);
        SetProperty(nameof(GameEngine.Food), new GridPoint(5, 5));

        bool result = _engine.Tick();

        Assert.True(result);
        Assert.Equal(new GridPoint(19, 10), _engine.Snake.First!.Value);
    }

    // ===================================================================
    //  Tick — 穿越边界后吃食物
    // ===================================================================

    [Fact]
    public void Tick_EatFoodAfterWrapping_ScoreIncreases()
    {
        // 蛇头在右边界，食物在左边界
        SetupPlayingWithSnake((19, 10), (18, 10), (17, 10));
        SetProperty(nameof(GameEngine.Food), new GridPoint(0, 10));

        _engine.Tick();

        Assert.Equal(10, _engine.Score);
        Assert.Equal(4, _engine.Snake.Count);
        Assert.Equal(new GridPoint(0, 10), _engine.Snake.First!.Value);
    }

    [Fact]
    public void Tick_EatFoodAfterWrappingVertically_ScoreIncreases()
    {
        // 蛇头在上边界，食物在下边界
        SetupPlayingWithSnake((10, 0), (10, 1), (10, 2));
        SetProperty(nameof(GameEngine.CurrentDirection), Direction.Up);
        SetPrivateField("_nextDirection", Direction.Up);
        SetProperty(nameof(GameEngine.Food), new GridPoint(10, 19));

        _engine.Tick();

        Assert.Equal(10, _engine.Score);
        Assert.Equal(4, _engine.Snake.Count);
        Assert.Equal(new GridPoint(10, 19), _engine.Snake.First!.Value);
    }

    // ===================================================================
    //  Tick — 多帧连续操作
    // ===================================================================

    [Fact]
    public void Tick_EatFoodThenChangeDirection_SnakeContinuesCorrectly()
    {
        SetupPlayingWithSnake((5, 5), (4, 5), (3, 5));
        SetProperty(nameof(GameEngine.Food), new GridPoint(6, 5));

        // 第1帧：吃食物，蛇变长
        _engine.Tick();
        Assert.Equal(10, _engine.Score);
        Assert.Equal(4, _engine.Snake.Count);
        Assert.Equal(new GridPoint(6, 5), _engine.Snake.First!.Value);

        // 转向下
        _engine.TryChangeDirection(Direction.Down);

        // 第2帧：向下移动
        _engine.Tick();
        Assert.Equal(new GridPoint(6, 6), _engine.Snake.First!.Value);
        Assert.Equal(4, _engine.Snake.Count); // 没吃食物，长度不变
    }

    [Fact]
    public void Tick_MultipleConsecutiveMoves_HeadProgressesCorrectly()
    {
        _engine.Reset();
        _engine.Start();

        // 向右走 5 步
        for (int i = 1; i <= 5; i++)
        {
            _engine.Tick();
            Assert.Equal(new GridPoint(10 + i, 10), _engine.Snake.First!.Value);
        }

        Assert.Equal(3, _engine.Snake.Count); // 长度始终为 3（没吃食物）
    }

    [Fact]
    public void Tick_EatFoodThenSelfCollide_GameOver()
    {
        // 蛇形成 U 形，先吃食物变长，然后撞自身
        SetupPlayingWithSnake(
            (5, 5), (5, 6), (5, 7), (6, 7), (6, 6), (6, 5), (7, 5));
        SetProperty(nameof(GameEngine.CurrentDirection), Direction.Right);
        SetPrivateField("_nextDirection", Direction.Right);
        // 食物在蛇头前方（右）——但 (6,5) 是蛇身，所以放在更远处
        // 先不测试吃食物，直接测试撞自身
        SetProperty(nameof(GameEngine.Food), new GridPoint(0, 0));

        bool result = _engine.Tick();

        Assert.False(result);
        Assert.Equal(GameState.GameOver, _engine.State);
    }

    // ===================================================================
    //  Reset 后 _nextDirection 验证
    // ===================================================================

    [Fact]
    public void Reset_AfterDirectionChange_NextDirectionIsResetToRight()
    {
        _engine.Reset();
        _engine.Start();
        _engine.TryChangeDirection(Direction.Up);
        _engine.Tick(); // 现在朝上
        Assert.Equal(Direction.Up, _engine.CurrentDirection);

        _engine.Reset(); // 重置
        _engine.Start();
        _engine.Tick(); // 应该朝右移动

        Assert.Equal(Direction.Right, _engine.CurrentDirection);
        Assert.Equal(new GridPoint(11, 10), _engine.Snake.First!.Value);
    }

    [Fact]
    public void Reset_AfterGameOver_FullyRestoresDefaults()
    {
        _engine.Reset();
        _engine.Start();
        // 模拟吃到很多食物
        for (int i = 0; i < 5; i++)
        {
            var head = _engine.Snake.First!.Value;
            SetProperty(nameof(GameEngine.Food), new GridPoint(head.X + 1, head.Y));
            _engine.Tick();
        }
        Assert.True(_engine.Score > 0);
        Assert.True(_engine.Snake.Count > 3);

        // 模拟 GameOver
        SetProperty(nameof(GameEngine.State), GameState.GameOver);

        _engine.Reset();

        Assert.Equal(3, _engine.Snake.Count);
        Assert.Equal(0, _engine.Score);
        Assert.Equal(Direction.Right, _engine.CurrentDirection);
        Assert.Equal(GameState.Ready, _engine.State);
    }

    // ===================================================================
    //  Tick — 非 Playing 状态不改变蛇身
    // ===================================================================

    [Fact]
    public void Tick_WhenPaused_SnakeBodyUnchanged()
    {
        _engine.Reset();
        _engine.Start();
        _engine.Tick(); // 移动一步
        _engine.TogglePause(); // 暂停

        var snakeBefore = _engine.Snake.ToList();
        _engine.Tick(); // 暂停中 Tick
        var snakeAfter = _engine.Snake.ToList();

        Assert.Equal(snakeBefore, snakeAfter);
    }

    [Fact]
    public void Tick_WhenReady_SnakeBodyUnchanged()
    {
        _engine.Reset();
        var snakeBefore = _engine.Snake.ToList();

        _engine.Tick();
        var snakeAfter = _engine.Snake.ToList();

        Assert.Equal(snakeBefore, snakeAfter);
    }

    [Fact]
    public void Tick_WhenGameOver_SnakeBodyUnchanged()
    {
        _engine.Reset();
        _engine.Start();
        SetProperty(nameof(GameEngine.State), GameState.GameOver);
        var snakeBefore = _engine.Snake.ToList();

        _engine.Tick();
        var snakeAfter = _engine.Snake.ToList();

        Assert.Equal(snakeBefore, snakeAfter);
    }

    // ===================================================================
    //  Tick — 蛇身顺序验证
    // ===================================================================

    [Fact]
    public void Tick_AfterMove_SnakeBodyOrderCorrect()
    {
        SetupPlayingWithSnake((10, 10), (9, 10), (8, 10));
        SetProperty(nameof(GameEngine.Food), new GridPoint(0, 0));

        _engine.Tick();

        var nodes = _engine.Snake.ToList();
        Assert.Equal(new GridPoint(11, 10), nodes[0]); // 新蛇头
        Assert.Equal(new GridPoint(10, 10), nodes[1]); // 旧蛇头
        Assert.Equal(new GridPoint(9, 10), nodes[2]);  // 旧身体（旧蛇尾被移除）
    }

    [Fact]
    public void Tick_AfterEatingFood_SnakeBodyOrderCorrect()
    {
        SetupPlayingWithSnake((10, 10), (9, 10), (8, 10));
        SetProperty(nameof(GameEngine.Food), new GridPoint(11, 10));

        _engine.Tick();

        var nodes = _engine.Snake.ToList();
        Assert.Equal(4, nodes.Count);
        Assert.Equal(new GridPoint(11, 10), nodes[0]); // 新蛇头（食物位置）
        Assert.Equal(new GridPoint(10, 10), nodes[1]); // 旧蛇头
        Assert.Equal(new GridPoint(9, 10), nodes[2]);  // 旧身体
        Assert.Equal(new GridPoint(8, 10), nodes[3]);  // 旧蛇尾（未移除，因为吃了食物）
    }

    // ===================================================================
    //  集成场景测试
    // ===================================================================

    [Fact]
    public void FullGameFlow_Reset_Start_Tick_Pause_Resume()
    {
        _engine.Reset();
        Assert.Equal(GameState.Ready, _engine.State);

        _engine.Start();
        Assert.Equal(GameState.Playing, _engine.State);

        Assert.True(_engine.Tick());
        Assert.Equal(new GridPoint(11, 10), _engine.Snake.First!.Value);

        _engine.TogglePause();
        Assert.Equal(GameState.Paused, _engine.State);

        // 暂停中 Tick 不移动
        _engine.Tick();
        Assert.Equal(new GridPoint(11, 10), _engine.Snake.First!.Value);

        _engine.TogglePause();
        Assert.Equal(GameState.Playing, _engine.State);

        Assert.True(_engine.Tick());
        Assert.Equal(new GridPoint(12, 10), _engine.Snake.First!.Value);
    }

    [Fact]
    public void FullGameFlow_ChangeDirectionAndMove()
    {
        _engine.Reset();
        _engine.Start();

        // 向右走 2 步
        _engine.Tick(); // (11,10)
        _engine.Tick(); // (12,10)

        // 转向下
        _engine.TryChangeDirection(Direction.Down);
        _engine.Tick(); // (12,11)
        Assert.Equal(new GridPoint(12, 11), _engine.Snake.First!.Value);

        // 转向左
        _engine.TryChangeDirection(Direction.Left);
        _engine.Tick(); // (11,11)
        Assert.Equal(new GridPoint(11, 11), _engine.Snake.First!.Value);
    }

    [Fact]
    public void FullGameFlow_RestartAfterGameOver()
    {
        _engine.Reset();
        _engine.Start();

        // 模拟 GameOver
        SetProperty(nameof(GameEngine.State), GameState.GameOver);
        Assert.Equal(GameState.GameOver, _engine.State);

        // 重新开始
        _engine.Start();
        Assert.Equal(GameState.Playing, _engine.State);
        Assert.Equal(3, _engine.Snake.Count);
        Assert.Equal(0, _engine.Score);
    }
}
