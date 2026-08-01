using System;
using Avalonia.Controls;
using Avalonia.Input;
using SnakeGame.ViewModels;

namespace SnakeGame.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        // 窗口获得焦点后才能接收键盘事件
        this.Loaded += (_, _) => this.Focus();
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);

        // 将 Canvas 引用注入到 ViewModel
        if (DataContext is GameViewModel vm)
        {
            vm.GameCanvas = this.FindControl<Canvas>("GameCanvas");
            vm.RenderCanvas(); // 初始渲染
        }
    }

    private void Window_KeyDown(object? sender, KeyEventArgs e)
    {
        if (DataContext is not GameViewModel vm) return;

        // 调速键：+ / - 随时可用
        if (e.Key == Key.Add || e.Key == Key.OemPlus)
        {
            vm.SpeedUp();
            e.Handled = true;
            return;
        }
        if (e.Key == Key.Subtract || e.Key == Key.OemMinus)
        {
            vm.SpeedDown();
            e.Handled = true;
            return;
        }

        string key = e.Key switch
        {
            Key.Up => "Up",
            Key.Down => "Down",
            Key.Left => "Left",
            Key.Right => "Right",
            Key.W => "W",
            Key.A => "A",
            Key.S => "S",
            Key.D => "D",
            Key.Space => "Space",
            _ => ""
        };

        if (!string.IsNullOrEmpty(key))
        {
            vm.HandleKey(key);
            e.Handled = true;
        }
    }
}
