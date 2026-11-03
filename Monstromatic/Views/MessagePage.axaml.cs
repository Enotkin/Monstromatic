using Avalonia.Interactivity;

namespace Monstromatic.Views;

public partial class MessagePage : DialogPage<bool>
{
    public MessagePage()
    {
        InitializeComponent();
    }

    public MessagePage(string section, string heading, string subtitle, string body, string? confirmText = null)
        : this()
    {
        SectionLabel.Text = section.ToUpperInvariant();
        HeadingTextBlock.Text = heading;
        SubtitleTextBlock.Text = subtitle;
        SubtitleTextBlock.IsVisible = !string.IsNullOrWhiteSpace(subtitle);
        BodyTextBlock.Text = body;
        Body.IsVisible = !string.IsNullOrWhiteSpace(body);
        ConfirmButton.Content = confirmText;
        ConfirmButton.IsVisible = confirmText is not null;
        CancelButton.Content = confirmText is null ? "Понятно" : "Отмена";
    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        CancelButton.Focus();
    }

    private void ConfirmButton_OnClick(object? sender, RoutedEventArgs e) => Finish(true);

    private void CancelButton_OnClick(object? sender, RoutedEventArgs e) => Finish(false);
}
