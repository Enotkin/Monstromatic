using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;

namespace Monstromatic.Views;

public partial class LevelControl : UserControl
{
    public static readonly StyledProperty<int> LevelProperty =
        AvaloniaProperty.Register<LevelControl, int>(nameof(Level));

    public static readonly StyledProperty<ICommand?> DecreaseCommandProperty =
        AvaloniaProperty.Register<LevelControl, ICommand?>(nameof(DecreaseCommand));

    public static readonly StyledProperty<ICommand?> IncreaseCommandProperty =
        AvaloniaProperty.Register<LevelControl, ICommand?>(nameof(IncreaseCommand));

    public LevelControl()
    {
        InitializeComponent();
    }

    public int Level
    {
        get => GetValue(LevelProperty);
        set => SetValue(LevelProperty, value);
    }

    public ICommand? DecreaseCommand
    {
        get => GetValue(DecreaseCommandProperty);
        set => SetValue(DecreaseCommandProperty, value);
    }

    public ICommand? IncreaseCommand
    {
        get => GetValue(IncreaseCommandProperty);
        set => SetValue(IncreaseCommandProperty, value);
    }
}
