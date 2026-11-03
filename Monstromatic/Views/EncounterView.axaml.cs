using System;
using System.Reactive;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using Monstromatic.ViewModels;
using ReactiveUI;
using ReactiveUI.Avalonia;

namespace Monstromatic.Views;

public partial class EncounterView : ReactiveWindow<EncounterViewModel>
{
    public EncounterView()
    {
        InitializeComponent();

        this.WhenActivated(disposables =>
            disposables(ViewModel?.ShowBestiaryMessage.RegisterHandler(DoShowBestiaryMessage)
                        ?? throw new InvalidOperationException()));

        AddColorChoices();
#if DEBUG
        this.AttachDevTools();
#endif
    }

    protected override void OnOpened(EventArgs e)
    {
        base.OnOpened(e);
        // Size the first monster to its content, then leave resizing to the user.
        Dispatcher.UIThread.Post(() =>
        {
            var height = Math.Max(MinHeight, Bounds.Height);
            if (Screens.ScreenFromWindow(this) is { } screen)
                height = Math.Min(height, screen.WorkingArea.Height / screen.Scaling * 0.9);

            SizeToContent = SizeToContent.Manual;
            Height = height;
        }, DispatcherPriority.Loaded);
    }

    private void AddColorChoices()
    {
        const uint violet = 0xFFC4A1F2;
        (string Name, uint Color)[] colors =
        [
            ("Графитовый", 0xFFADB0BE), ("Белый", 0xFFF0ECF3), ("Красный", 0xFFFF858D),
            ("Голубой", 0xFF81C8FE), ("Жёлтый", 0xFFFFE87E), ("Оранжевый", 0xFFFFB180),
            ("Розовый", 0xFFFF9BDC), ("Фиолетовый", violet), ("Зелёный", 0xFF94DCA3)
        ];

        ApplyGroupColor(Color.FromUInt32(violet));
        foreach (var (name, color) in colors)
        {
            var brush = new SolidColorBrush(color);
            var item = new MenuItem
            {
                Header = name, ToggleType = MenuItemToggleType.Radio, GroupName = "EncounterColor", IsChecked = color == violet,
                Icon = new Border { Width = 12, Height = 12, CornerRadius = new CornerRadius(4), Background = brush }
            };
            item.Click += (_, _) => ApplyGroupColor(brush.Color);
            ColorMenu.Items.Add(item);
        }
    }

    private void ApplyGroupColor(Color color)
    {
        Resources["GroupAccentBrush"] = new SolidColorBrush(color);
        Resources["GroupHeaderBrush"] = Tint(color, 0.38);
        Resources["GroupCardBrush"] = Tint(color, 0.19);
    }

    private static SolidColorBrush Tint(Color accent, double strength)
    {
        // Mix into the dark surface to keep the light type legible for every swatch.
        var surface = Color.FromRgb(26, 23, 33);
        byte Mix(byte value, byte background) => (byte)Math.Round(value * strength + background * (1 - strength));
        return new SolidColorBrush(Color.FromRgb(Mix(accent.R, surface.R), Mix(accent.G, surface.G), Mix(accent.B, surface.B)));
    }

    private Task DoShowBestiaryMessage(IInteractionContext<string, Unit> interactionContext)
    {
        var flyout = new Flyout
        {
            Content = new TextBlock
            {
                Text = interactionContext.Input,
                TextWrapping = TextWrapping.Wrap,
                MaxWidth = 230
            }
        };

        Dispatcher.UIThread.Post(() => flyout.ShowAt(GroupActionsButton));
        interactionContext.SetOutput(Unit.Default);
        return Task.CompletedTask;
    }
}
