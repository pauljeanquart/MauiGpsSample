namespace MauiGpsSample.Views;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnOpenDetailsClicked(object? sender, EventArgs e)
    {
        var text = string.IsNullOrWhiteSpace(NameEntry.Text) ? "Hello from Home" : NameEntry.Text;
        await Shell.Current.GoToAsync(nameof(DetailsPage), new Dictionary<string, object>
        {
            ["Title"] = "Details",
            ["Message"] = text
        });
    }

    private async void OnGoToLocationClicked(object? sender, EventArgs e)
        => await Shell.Current.GoToAsync("//location");
}
