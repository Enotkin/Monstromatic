using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace Monstromatic.Views;

public partial class DialogHeader : UserControl
{
    public DialogHeader()
    {
        InitializeComponent();
    }

    private void CloseClicked(object? sender, RoutedEventArgs e) =>
        (TopLevel.GetTopLevel(this) as Window)?.Close();

    private void TitlePressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed && TopLevel.GetTopLevel(this) is Window window)
        {
            if (e.ClickCount == 2 && window.CanResize && window.CanMaximize)
            {
                window.WindowState = window.WindowState == WindowState.Maximized
                    ? WindowState.Normal
                    : WindowState.Maximized;
            }
            else
            {
                window.BeginMoveDrag(e);
            }

            e.Handled = true;
        }
    }
}
