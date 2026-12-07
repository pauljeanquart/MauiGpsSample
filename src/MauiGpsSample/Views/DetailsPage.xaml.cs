namespace MauiGpsSample.Views;

/// <summary>
/// Receives its data through Shell navigation parameters.
/// </summary>
public partial class DetailsPage : ContentPage, IQueryAttributable
{
    public DetailsPage()
    {
        InitializeComponent();
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        var title = query.TryGetValue("Title", out var t) ? t?.ToString() : null;
        var message = query.TryGetValue("Message", out var m) ? m?.ToString() : null;

        Title = title ?? "Details";
        HeaderLabel.Text = title ?? "Details";
        MessageLabel.Text = message ?? "(no message)";
    }

    private async void OnBackClicked(object? sender, EventArgs e)
        => await Shell.Current.GoToAsync("..");
}
