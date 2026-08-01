using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using SnakeGame.Models;

namespace SnakeGame.ViewModels;

public partial class GameViewModel : ViewModelBase
{
    private readonly GameEngine _engine = new();
    private readonly DispatcherTimer _gameTimer;

    // 速度等级（1-5），默认 2（慢）
    private int _speedLevel = 2;
    private const int MinSpeed = 1;
    private const int MaxSpeed = 5;

    // 各等级对应定时器间隔（毫秒）：等级越高速度越快
    private static readonly int[] SpeedIntervals = { 250, 200, 150, 110, 80 };
    private static readonly string[] SpeedLabels  = { "很慢", "慢", "正常", "快", "很快" };

    // 绑定到界面的属性
    [ObservableProperty]
    public partial string ScoreText { get; set; } = "得分: 0";

    [ObservableProperty]
    public partial string StatusText { get; set; } = "按 Space 开始游戏";

    [ObservableProperty]
    public partial string HintText { get; set; } = "方向键 / WASD 控制方向 | Space 开始/暂停 | +/- 调速";

    [ObservableProperty]
    public partial bool IsOverlayVisible { get; set; } = true;

    [ObservableProperty]
    public partial string OverlayTitle { get; set; } = "贪吃蛇";

    [ObservableProperty]
    public partial string OverlaySubTitle { get; set; } = "按 Space 开始游戏";

    [ObservableProperty]
    public partial string SpeedText { get; set; } = "速度: 慢";

    // Canvas 引用，由 View 层注入
    public Canvas? GameCanvas { get; set; }

    public GameViewModel()
    {
        _engine.Reset();

        _gameTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(SpeedIntervals[_speedLevel - 1])
        };
        _gameTimer.Tick += OnGameTick;

        UpdateSpeedText();
        UpdateOverlay();
    }

    /// <summary>调高速度等级</summary>
    public void SpeedUp()
    {
        if (_speedLevel < MaxSpeed)
        {
            _speedLevel++;
            ApplySpeed();
        }
    }

    /// <summary>调低速度等级</summary>
    public void SpeedDown()
    {
        if (_speedLevel > MinSpeed)
        {
            _speedLevel--;
            ApplySpeed();
        }
    }

    /// <summary>应用当前速度到定时器</summary>
    private void ApplySpeed()
    {
        _gameTimer.Interval = TimeSpan.FromMilliseconds(SpeedIntervals[_speedLevel - 1]);
        UpdateSpeedText();
    }

    /// <summary>更新速度显示文本</summary>
    private void UpdateSpeedText()
    {
        SpeedText = $"速度: {SpeedLabels[_speedLevel - 1]}";
    }

    /// <summary>游戏定时器回调（每帧）</summary>
    private void OnGameTick(object? sender, EventArgs e)
    {
        if (_engine.State != GameState.Playing)
        {
            _gameTimer.Stop();
            UpdateOverlay();
            RenderCanvas();
            return;
        }

        bool alive = _engine.Tick();
        ScoreText = $"得分: {_engine.Score}";

        if (!alive)
        {
            _gameTimer.Stop();
            UpdateOverlay();
        }

        RenderCanvas();
    }

    /// <summary>处理按键输入</summary>
    public void HandleKey(string key)
    {
        switch (_engine.State)
        {
            case GameState.Ready:
            case GameState.GameOver:
                if (key == "Space")
                {
                    _engine.Start();
                    IsOverlayVisible = false;
                    _gameTimer.Start();
                    RenderCanvas();
                }
                break;

            case GameState.Playing:
                switch (key)
                {
                    case "Up" or "W":
                        _engine.TryChangeDirection(Direction.Up);
                        break;
                    case "Down" or "S":
                        _engine.TryChangeDirection(Direction.Down);
                        break;
                    case "Left" or "A":
                        _engine.TryChangeDirection(Direction.Left);
                        break;
                    case "Right" or "D":
                        _engine.TryChangeDirection(Direction.Right);
                        break;
                    case "Space":
                        _engine.TogglePause();
                        UpdateOverlay();
                        break;
                }
                break;

            case GameState.Paused:
                if (key == "Space")
                {
                    _engine.TogglePause();
                    UpdateOverlay();
                    _gameTimer.Start();
                }
                break;
        }
    }

    /// <summary>更新遮罩层显示内容</summary>
    private void UpdateOverlay()
    {
        switch (_engine.State)
        {
            case GameState.Ready:
                IsOverlayVisible = true;
                OverlayTitle = "贪吃蛇";
                OverlaySubTitle = "按 Space 开始游戏";
                StatusText = "按 Space 开始游戏";
                break;

            case GameState.Paused:
                IsOverlayVisible = true;
                OverlayTitle = "已暂停";
                OverlaySubTitle = "按 Space 继续";
                StatusText = "已暂停 - 按 Space 继续";
                break;

            case GameState.GameOver:
                IsOverlayVisible = true;
                OverlayTitle = "游戏结束";
                OverlaySubTitle = $"最终得分: {_engine.Score}\n按 Space 重新开始";
                StatusText = "游戏结束";
                break;

            case GameState.Playing:
                IsOverlayVisible = false;
                StatusText = "游戏中...";
                break;
        }
    }

    /// <summary>在 Canvas 上重绘游戏画面</summary>
    public void RenderCanvas()
    {
        var canvas = GameCanvas;
        if (canvas == null) return;

        canvas.Children.Clear();

        int cellSize = GameEngine.CellSize;
        int w = GameEngine.GridWidth;
        int h = GameEngine.GridHeight;

        // 1. 绘制棋盘格背景
        for (int x = 0; x < w; x++)
        {
            for (int y = 0; y < h; y++)
            {
                var bg = new Avalonia.Controls.Shapes.Rectangle
                {
                    Width = cellSize,
                    Height = cellSize,
                    Fill = (x + y) % 2 == 0
                        ? new SolidColorBrush(Color.Parse("#2D2D2D"))
                        : new SolidColorBrush(Color.Parse("#3A3A3A")),
                    Stroke = new SolidColorBrush(Color.Parse("#1A1A1A")),
                    StrokeThickness = 0.5
                };
                Canvas.SetLeft(bg, x * cellSize);
                Canvas.SetTop(bg, y * cellSize);
                canvas.Children.Add(bg);
            }
        }

        // 2. 绘制食物（红色圆形）
        var food = new Avalonia.Controls.Shapes.Ellipse
        {
            Width = cellSize - 2,
            Height = cellSize - 2,
            Fill = new SolidColorBrush(Color.Parse("#FF4444"))
        };
        Canvas.SetLeft(food, _engine.Food.X * cellSize + 1);
        Canvas.SetTop(food, _engine.Food.Y * cellSize + 1);
        canvas.Children.Add(food);

        // 3. 绘制蛇身（渐变色：头部深色，尾部浅色）
        int totalSegments = _engine.Snake.Count;
        int index = 0;
        foreach (var segment in _engine.Snake)
        {
            // 计算渐变：从亮绿到头部的深绿
            double ratio = totalSegments > 1 ? (double)index / (totalSegments - 1) : 0;
            byte r = (byte)(50 + ratio * 0);
            byte g = (byte)(220 - ratio * 100);
            byte b = (byte)(50 + ratio * 0);

            var segmentRect = new Avalonia.Controls.Shapes.Rectangle
            {
                Width = cellSize - 1,
                Height = cellSize - 1,
                Fill = new SolidColorBrush(Color.Parse($"#FF{r:X2}{g:X2}{b:X2}")),
                RadiusX = index == 0 ? 4 : 2, // 蛇头圆角更大
                RadiusY = index == 0 ? 4 : 2
            };
            Canvas.SetLeft(segmentRect, segment.X * cellSize + 0.5);
            Canvas.SetTop(segmentRect, segment.Y * cellSize + 0.5);
            canvas.Children.Add(segmentRect);

            // 蛇头额外绘制眼睛
            if (index == 0)
            {
                DrawEyes(canvas, segment, cellSize);
            }

            index++;
        }
    }

    /// <summary>在蛇头上绘制眼睛</summary>
    private void DrawEyes(Canvas canvas, GridPoint head, int cellSize)
    {
        var dir = _engine.CurrentDirection;
        double eyeSize = 4;
        double pupilSize = 2;

        // 根据方向确定两只眼睛的偏移
        double lx, ly, rx, ry;
        double cx = head.X * cellSize;
        double cy = head.Y * cellSize;

        switch (dir)
        {
            case Direction.Up:
                lx = cx + 4; ly = cy + 4;
                rx = cx + cellSize - 4 - eyeSize; ry = cy + 4;
                break;
            case Direction.Down:
                lx = cx + 4; ly = cy + cellSize - 4 - eyeSize;
                rx = cx + cellSize - 4 - eyeSize; ry = cy + cellSize - 4 - eyeSize;
                break;
            case Direction.Left:
                lx = cx + 4; ly = cy + 4;
                rx = cx + 4; ry = cy + cellSize - 4 - eyeSize;
                break;
            default: // Right
                lx = cx + cellSize - 4 - eyeSize; ly = cy + 4;
                rx = cx + cellSize - 4 - eyeSize; ry = cy + cellSize - 4 - eyeSize;
                break;
        }

        // 左眼白色底
        var leftEye = new Avalonia.Controls.Shapes.Ellipse
        {
            Width = eyeSize, Height = eyeSize,
            Fill = new SolidColorBrush(Colors.White)
        };
        Canvas.SetLeft(leftEye, lx);
        Canvas.SetTop(leftEye, ly);
        canvas.Children.Add(leftEye);

        // 左眼瞳孔
        var leftPupil = new Avalonia.Controls.Shapes.Ellipse
        {
            Width = pupilSize, Height = pupilSize,
            Fill = new SolidColorBrush(Colors.Black)
        };
        Canvas.SetLeft(leftPupil, lx + 1);
        Canvas.SetTop(leftPupil, ly + 1);
        canvas.Children.Add(leftPupil);

        // 右眼白色底
        var rightEye = new Avalonia.Controls.Shapes.Ellipse
        {
            Width = eyeSize, Height = eyeSize,
            Fill = new SolidColorBrush(Colors.White)
        };
        Canvas.SetLeft(rightEye, rx);
        Canvas.SetTop(rightEye, ry);
        canvas.Children.Add(rightEye);

        // 右眼瞳孔
        var rightPupil = new Avalonia.Controls.Shapes.Ellipse
        {
            Width = pupilSize, Height = pupilSize,
            Fill = new SolidColorBrush(Colors.Black)
        };
        Canvas.SetLeft(rightPupil, rx + 1);
        Canvas.SetTop(rightPupil, ry + 1);
        canvas.Children.Add(rightPupil);
    }
}
