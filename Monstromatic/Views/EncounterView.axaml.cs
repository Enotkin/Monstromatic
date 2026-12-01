using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Reactive;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using Monstromatic.ViewModels;
using ReactiveUI;
using ReactiveUI.Avalonia;

namespace Monstromatic.Views;

public partial class EncounterView : ReactiveWindow<EncounterViewModel>
{
    private const double DefaultMinimumHeight = 180;
    private const double ScreenHeightRatio = 0.85;

    private readonly double _defaultWidth;
    private readonly HashSet<Guid> _individuallyToggledMonsters = [];
    private Dictionary<Guid, bool>? _mixedExpansion;
    private Size _previousClientSize;
    private bool _hasManualWidth;
    private bool _hasManualHeight;
    private bool _fitHeightOnNextLayout = true;

    public EncounterView()
    {
        InitializeComponent();
        _defaultWidth = Width;
        MinHeight = DefaultMinimumHeight;
        Height = DefaultMinimumHeight;
        MonsterItemControl.Items.CollectionChanged += OnMonsterItemsChanged;
        AddHandler(MonsterView.ExpansionToggledEvent, OnMonsterExpansionToggled);

        this.WhenActivated(disposables =>
            disposables(ViewModel?.ShowBestiaryMessage.RegisterHandler(DoShowBestiaryMessage)
                        ?? throw new InvalidOperationException()));

        AddColorChoices();
#if DEBUG
        this.AttachDevTools();
#endif
    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        LayoutUpdated += UpdateHeight;
        PositionChanged += OnScreenChanged;
        if (Screens is { } screens)
            screens.Changed += OnScreenChanged;
        UpdateHeight(this, e);
    }

    protected override void OnUnloaded(RoutedEventArgs e)
    {
        LayoutUpdated -= UpdateHeight;
        PositionChanged -= OnScreenChanged;
        if (Screens is { } screens)
            screens.Changed -= OnScreenChanged;
        base.OnUnloaded(e);
    }

    protected override void OnResized(WindowResizedEventArgs e)
    {
        if (IsLoaded && e.Reason is WindowResizeReason.User or WindowResizeReason.Unspecified)
        {
            // Some window managers also report layout-driven resizes as unspecified.
            var tolerance = e.Reason == WindowResizeReason.User ? 0.01 : 1 / RenderScaling;
            if (e.ClientSize.Width != _previousClientSize.Width)
                _hasManualWidth = Math.Abs(e.ClientSize.Width - _defaultWidth) > tolerance;
            if (e.ClientSize.Height != _previousClientSize.Height && !_fitHeightOnNextLayout)
                _hasManualHeight = e.ClientSize.Height < MaxHeight - tolerance;
        }

        _previousClientSize = e.ClientSize;
        base.OnResized(e);
    }

    private void OnMonsterDividerDoubleTapped(object? sender, TappedEventArgs e)
    {
        if (_hasManualWidth || _hasManualHeight)
        {
            _hasManualWidth = false;
            Width = _defaultWidth;
            RequestHeightFit();
            e.Handled = true;
            return;
        }

        var monsters = MonsterItemControl.Items.OfType<MonsterViewModel>().ToArray();
        if (monsters.Length == 0)
            return;

        var expandedCount = monsters.Count(monster => monster.IsExpanded);
        if (expandedCount > 0 && expandedCount < monsters.Length && _mixedExpansion is null)
            RememberMixedExpansion(monsters);

        var restoreMixed = expandedCount == monsters.Length ? _mixedExpansion : null;
        foreach (var monster in monsters)
        {
            monster.IsExpanded = restoreMixed is not null
                ? restoreMixed.GetValueOrDefault(monster.Id, true)
                : expandedCount == 0;
        }

        RequestHeightFit();
        e.Handled = true;
    }

    private void OnMonsterExpansionToggled(object? sender, RoutedEventArgs e)
    {
        if (e.Source is MonsterView { DataContext: MonsterViewModel monster })
            _individuallyToggledMonsters.Add(monster.Id);

        RememberMixedExpansion(MonsterItemControl.Items.OfType<MonsterViewModel>());
        RequestHeightFit();
    }

    private void OnMonsterItemsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.Action == NotifyCollectionChangedAction.Move)
            return;

        RequestHeightFit();
        if (_mixedExpansion is not { } mixedExpansion || e.Action == NotifyCollectionChangedAction.Add)
            return;

        var remainingIds = MonsterItemControl.Items.OfType<MonsterViewModel>().Select(monster => monster.Id).ToHashSet();
        var hadIndividuallyToggledMonsters = _individuallyToggledMonsters.Count > 0;
        _individuallyToggledMonsters.IntersectWith(remainingIds);
        var remainingExpansion = mixedExpansion.Where(entry => remainingIds.Contains(entry.Key)).ToDictionary();
        if ((hadIndividuallyToggledMonsters && _individuallyToggledMonsters.Count == 0) ||
            !remainingExpansion.ContainsValue(true) || !remainingExpansion.ContainsValue(false))
        {
            ClearMixedExpansion();
        }
        else
        {
            _mixedExpansion = remainingExpansion;
        }
    }

    private void RememberMixedExpansion(IEnumerable<MonsterViewModel> monsters)
    {
        var expansion = monsters.ToDictionary(monster => monster.Id, monster => monster.IsExpanded);
        if (expansion.ContainsValue(true) && expansion.ContainsValue(false))
            _mixedExpansion = expansion;
        else
            ClearMixedExpansion();
    }

    private void ClearMixedExpansion()
    {
        _mixedExpansion = null;
        _individuallyToggledMonsters.Clear();
    }

    private void RequestHeightFit()
    {
        _fitHeightOnNextLayout = true;
        InvalidateMeasure();
    }

    private void OnScreenChanged(object? sender, EventArgs e) => InvalidateMeasure();

    private void UpdateMonsterFades(object? sender, RoutedEventArgs e)
    {
        var offset = MonsterScrollViewer.Offset.Y;
        MonsterFadeTop.IsVisible = offset > 0.5;
        MonsterFadeBottom.IsVisible = MonsterScrollViewer.ScrollBarMaximum.Y - offset > 0.5;
    }

    private void UpdateHeight(object? sender, EventArgs e)
    {
        // The scroll viewer measures the cards at their full height even when the list is clipped.
        var listHeight = Math.Max(MonsterItemControl.DesiredSize.Height, EmptyListMessage.DesiredSize.Height);
        var contentHeight = EncounterFrame.Bounds.Height - MonsterList.Bounds.Height + listHeight;
        var heightLimit = Math.Min(contentHeight, GetScreenHeightLimit());
        MinHeight = Math.Min(DefaultMinimumHeight, heightLimit);
        MaxHeight = heightLimit;

        if (!_fitHeightOnNextLayout && ClientSize.Height <= heightLimit)
            return;

        _fitHeightOnNextLayout = false;
        _hasManualHeight = false;
        Height = heightLimit;
    }

    private double GetScreenHeightLimit()
    {
        var screens = Screens;
        var screen = screens?.ScreenFromWindow(this) ?? screens?.Primary;
        if (screen is null)
            return double.PositiveInfinity;

        var frameHeight = Math.Max(0, (FrameSize ?? ClientSize).Height - ClientSize.Height);
        return Math.Max(1, Math.Floor(screen.Bounds.Height * ScreenHeightRatio) / screen.Scaling - frameHeight);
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
