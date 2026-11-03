using Avalonia.Interactivity;
using Monstromatic.ViewModels;

namespace Monstromatic.Views;

public partial class ProfileNamePage : DialogPage<string?>
{
    public ProfileNamePage()
    {
        InitializeComponent();
    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        NameField.Focus();
        NameField.SelectAll();
    }

    private void SaveButton_OnClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is ProfileNameViewModel { CanSave: true } viewModel)
        {
            Finish(viewModel.Name.Trim());
        }
    }

    private void CancelButton_OnClick(object? sender, RoutedEventArgs e) => Finish(null);
}
