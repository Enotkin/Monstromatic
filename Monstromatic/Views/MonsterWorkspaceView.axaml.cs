using Avalonia.Controls;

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
}
