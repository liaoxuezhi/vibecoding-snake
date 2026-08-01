namespace SnakeGame.Models;

/// <summary>
/// 游戏状态
/// </summary>
public enum GameState
{
    Ready,     // 准备中，尚未开始
    Playing,   // 游戏进行中
    Paused,    // 暂停
    GameOver   // 游戏结束
}
