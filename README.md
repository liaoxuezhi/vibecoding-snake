# 🐍 Snake Game

基于 **Avalonia UI 12** + **MVVM** 架构的跨平台贪吃蛇游戏，使用 .NET 10 构建。

---

## ✨ 功能特性

- 经典贪吃蛇玩法，支持**无边界穿越**（蛇可穿墙而出）
- 深色主题 UI，Canvas 动态渲染蛇身与眼睛
- 键盘控制：方向键 / WASD 移动，Space 暂停
- 实时显示分数与游戏状态

---

## 🛠️ 技术栈

| 技术 | 版本 |
|------|------|
| .NET | 10.0 |
| Avalonia UI | 12.1.1 |
| CommunityToolkit.Mvvm | 8.4.2 |

---

## 📁 项目结构

```
snake/
├── Models/
│   ├── Direction.cs        # 方向枚举
│   ├── GameState.cs        # 游戏状态枚举
│   └── GridPoint.cs        # 网格坐标结构体
├── ViewModels/
│   └── GameViewModel.cs    # 游戏视图模型（绑定 + 渲染 + 输入）
├── Views/
│   └── MainWindow.axaml    # 主窗口 XAML 布局
├── GameEngine.cs           # 核心游戏引擎逻辑
├── App.axaml               # 应用配置
└── SnakeGame.csproj        # 项目文件
```

---

## 🚀 快速开始

### 环境要求

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

### 运行

```bash
dotnet run
```

### 构建发布版本

```bash
dotnet publish -c Release
```

---

## 🎮 操作说明

| 按键 | 功能 |
|------|------|
| ↑ ↓ ← → / W A S D | 移动蛇的方向 |
| Space | 暂停 / 继续 |

---

## 📝 License

MIT License
