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
        (string Name, uint Color)[] colors =
        [
            ("Графитовый", 0xFF645B70), ("Белый", 0xFFEBE6EE), ("Красный", 0xFFEA8991),
            ("Голубой", 0xFF81C8FE), ("Жёлтый", 0xFFFFE87E), ("Оранжевый", 0xFFFFB180),
            ("Розовый", 0xFFFF9BDC), ("Фиолетовый", 0xFFBB96F3), ("Зелёный", 0xFF94DCA3)
        ];

        foreach (var (name, color) in colors)
        {
            var brush = new SolidColorBrush(color);
            var item = new MenuItem
            {
                Header = name, ToggleType = MenuItemToggleType.Radio, GroupName = "EncounterColor",
                Icon = new Border { Width = 12, Height = 12, CornerRadius = new CornerRadius(4), Background = brush }
            };
            item.Click += (_, _) =>
            {
                EncounterFrame.BorderBrush = brush;
                LevelBadge.BorderBrush = brush;
            };
            ColorMenu.Items.Add(item);
        }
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

        Dispatcher.UIThread.Post(() => flyout.ShowAt(EncounterHeader));
        interactionContext.SetOutput(Unit.Default);
        return Task.CompletedTask;
    }
}
