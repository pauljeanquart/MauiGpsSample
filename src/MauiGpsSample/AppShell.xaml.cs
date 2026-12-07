using MauiGpsSample.Views;

namespace MauiGpsSample;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Pages that are pushed onto the navigation stack (not tabs).
        Routing.RegisterRoute(nameof(DetailsPage), typeof(DetailsPage));
    }
}
