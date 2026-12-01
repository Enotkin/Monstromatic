using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace Monstromatic.Views;

public partial class MonsterWorkspaceView : UserControl
{
    private ScrollViewer? _categoryScrollViewer;

    public MonsterWorkspaceView()
    {
        InitializeComponent();
        CategoryPicker.Loaded += OnCategoryPickerLoaded;
        CategoryPicker.Unloaded += OnCategoryPickerUnloaded;
        CategoryPicker.AddHandler(PointerWheelChangedEvent, OnCategoryWheelChanged, RoutingStrategies.Tunnel);
    }

    private void OnCategoryPickerLoaded(object? sender, RoutedEventArgs e)
    {
        _categoryScrollViewer = CategoryPicker.GetVisualDescendants().OfType<ScrollViewer>().FirstOrDefault();
        if (_categoryScrollViewer is not null)
            _categoryScrollViewer.ScrollChanged += OnCategoryScrollChanged;
        UpdateCategoryFades();
    }

    private void OnCategoryPickerUnloaded(object? sender, RoutedEventArgs e)
    {
        if (_categoryScrollViewer is not null)
            _categoryScrollViewer.ScrollChanged -= OnCategoryScrollChanged;
        _categoryScrollViewer = null;
    }

    private void OnCategoryWheelChanged(object? sender, PointerWheelEventArgs e)
    {
        if (_categoryScrollViewer is not { } scrollViewer)
            return;

        var maximum = Math.Max(0, scrollViewer.Extent.Width - scrollViewer.Viewport.Width);
        var delta = Math.Abs(e.Delta.X) > Math.Abs(e.Delta.Y) ? e.Delta.X : e.Delta.Y;
        if (maximum <= 0 || delta == 0)
            return;

        scrollViewer.Offset = new Vector(Math.Clamp(scrollViewer.Offset.X - delta * 48, 0, maximum), 0);
        e.Handled = true;
        UpdateCategoryFades();
    }

    private void OnCategoryScrollChanged(object? sender, ScrollChangedEventArgs e) => UpdateCategoryFades();

    private void UpdateCategoryFades()
    {
        var scrollViewer = _categoryScrollViewer;
        CategoryFadeLeft.IsVisible = scrollViewer is not null && scrollViewer.Offset.X > 0.5;
        CategoryFadeRight.IsVisible = scrollViewer is not null &&
            scrollViewer.Extent.Width - scrollViewer.Viewport.Width - scrollViewer.Offset.X > 0.5;
    }

    private void OnFeatureScrollLoaded(object? sender, RoutedEventArgs e) => UpdateFeatureFades();

    private void OnFeatureScrollChanged(object? sender, ScrollChangedEventArgs e) => UpdateFeatureFades();

    private void UpdateFeatureFades()
    {
        FeatureFadeTop.IsVisible = FeatureScrollViewer.Offset.Y > 0.5;
        FeatureFadeBottom.IsVisible =
            FeatureScrollViewer.Extent.Height - FeatureScrollViewer.Viewport.Height - FeatureScrollViewer.Offset.Y > 0.5;
    }

    protected override void OnSizeChanged(SizeChangedEventArgs e)
    {
        base.OnSizeChanged(e);
        Classes.Set("compact", e.NewSize.Height < 410);
    }
}
