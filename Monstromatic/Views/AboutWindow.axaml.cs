using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Monstromatic.Utils;

namespace Monstromatic.Views;

public partial class AboutWindow : Window
{
    private readonly IProcessHelper _processHelper;

    public AboutWindow()
    {
        InitializeComponent();
#if DEBUG
        this.AttachDevTools();
#endif
    }

    public AboutWindow(IProcessHelper processHelper) : this()
    {
        _processHelper = processHelper;
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
        this.GetControl<TextBlock>("InfoTextBlock").Text =
            $"Версия {GetType().Assembly.GetName().Version?.ToString(3)}";
    }

    private void CloseButton_OnClick(object sender, RoutedEventArgs e)
    {
        this.Close();
    }

    private void Linkbutton_OnClick(object sender, RoutedEventArgs e)
    {
        try
        {
            _processHelper.StartNew("https://github.com/rumkit/Monstromatic");
        }
        catch
        {
            Console.Error.WriteLine("Cannot open the link. Process start failure.");
        }
    }
}
