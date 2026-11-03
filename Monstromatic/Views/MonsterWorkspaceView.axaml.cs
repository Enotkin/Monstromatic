using System;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace Monstromatic.Views;

public partial class MonsterWorkspaceView : UserControl
{
    public MonsterWorkspaceView()
    {
        InitializeComponent();
    }

    protected override void OnSizeChanged(SizeChangedEventArgs e)
    {
        base.OnSizeChanged(e);
        Classes.Set("compact", e.NewSize.Height < 410);
    }

    private void OnFeatureListSizeChanged(object? sender, SizeChangedEventArgs e)
    {
        if (sender is ItemsControl { ItemsPanelRoot: UniformGrid grid })
        {
            grid.Columns = Math.Max(1, (int)(e.NewSize.Width / 168));
        }
    }
}
