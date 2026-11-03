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
    private readonly MenuItem _minimize = new() { Header = "Свернуть", Icon = "−" };
    private readonly MenuItem _maximize = new() { Icon = "□" };
    private readonly MenuItem _close = new()
    {
        Header = "Закрыть окно", Icon = "×", InputGesture = new KeyGesture(Key.F4, KeyModifiers.Alt)
    };

    public CustomHeader()
    {
        InitializeComponent();
        if (_brandMark is null)
        {
            using var asset = AssetLoader.Open(new Uri("avares://Monstromatic/Assets/monstromatic.png"));
            _brandMark = Bitmap.DecodeToWidth(asset, 128, BitmapInterpolationMode.HighQuality);
        }
        BrandMark.Source = _brandMark;
        _minimize.Click += (_, _) =>
        {
            if (OwnerWindow is { } window)
                window.WindowState = WindowState.Minimized;
        };
        _maximize.Click += (_, _) => ToggleMaximize();
        _close.Click += (_, _) => OwnerWindow?.Close();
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

    public ItemCollection MenuItems => ((MenuFlyout)WindowMenuButton.Flyout!).Items;

    private Window? OwnerWindow => TopLevel.GetTopLevel(this) as Window;

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        OwnerWindow?.AddHandler(KeyDownEvent, WindowKeyDown, RoutingStrategies.Tunnel);
        if (!MenuItems.Contains(_close))
        {
            if (MenuItems.Count > 0)
                MenuItems.Add(new Separator());

            MenuItems.Add(_minimize);
            MenuItems.Add(_maximize);
            MenuItems.Add(_close);
        }
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (e.Root is Window window)
            window.RemoveHandler(KeyDownEvent, WindowKeyDown);

        base.OnDetachedFromVisualTree(e);
    }

    private void MenuOpening(object? sender, EventArgs e)
    {
        if (OwnerWindow is not { } window)
            return;

        _maximize.Header = window.WindowState == WindowState.Maximized ? "Восстановить размер" : "Развернуть";
        _maximize.IsEnabled = window.CanMaximize;
        _minimize.IsEnabled = window.CanMinimize;
    }

    private void WindowKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Space && e.KeyModifiers == KeyModifiers.Alt)
        {
            WindowMenuButton.Focus();
            WindowMenuButton.Flyout?.ShowAt(WindowMenuButton);
            e.Handled = true;
        }
    }

    private void TitlePressed(object? sender, PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed || OwnerWindow is not { } window)
            return;

        if (e.ClickCount == 2)
            ToggleMaximize();
        else
            window.BeginMoveDrag(e);

        e.Handled = true;
    }

    private void ToggleMaximize()
    {
        if (OwnerWindow is { CanMaximize: true } window)
            window.WindowState = window.WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
    }
}
