using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace Monstromatic.Views;

public partial class CustomHeader : UserControl
{
    public static readonly StyledProperty<string?> HeadingProperty =
        AvaloniaProperty.Register<CustomHeader, string?>(nameof(Heading));

    public static readonly StyledProperty<string?> CaptionProperty =
        AvaloniaProperty.Register<CustomHeader, string?>(nameof(Caption));

    public static readonly StyledProperty<Control?> ToolsProperty =
        AvaloniaProperty.Register<CustomHeader, Control?>(nameof(Tools));

    private static Bitmap? _brandMark;

    public CustomHeader()
    {
        InitializeComponent();
        if (_brandMark is null)
        {
            using var asset = AssetLoader.Open(new Uri("avares://Monstromatic/Assets/monstromatic.png"));
            _brandMark = Bitmap.DecodeToWidth(asset, 128, BitmapInterpolationMode.HighQuality);
        }
        BrandMark.Source = _brandMark;
    }

    public string? Heading
    {
        get => GetValue(HeadingProperty);
        set => SetValue(HeadingProperty, value);
    }

    public string? Caption
    {
        get => GetValue(CaptionProperty);
        set => SetValue(CaptionProperty, value);
    }

    public Control? Tools
    {
        get => GetValue(ToolsProperty);
        set => SetValue(ToolsProperty, value);
    }

    private Window? OwnerWindow => TopLevel.GetTopLevel(this) as Window;

    private void TitlePressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.ClickCount == 1 && e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            OwnerWindow?.BeginMoveDrag(e);
            e.Handled = true;
        }
    }

    private void MinimizeWindow(object? sender, RoutedEventArgs e)
    {
        if (OwnerWindow is { CanMinimize: true } window)
            window.WindowState = WindowState.Minimized;
    }

    private void CloseWindow(object? sender, RoutedEventArgs e) => OwnerWindow?.Close();
}
