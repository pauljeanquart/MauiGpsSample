namespace MauiGpsSample.Views;

public partial class LocationPage : ContentPage
{
    private Location? _lastLocation;
    private CancellationTokenSource? _cts;
    private bool _isTracking;

    public LocationPage()
    {
        InitializeComponent();
    }

    private async void OnGetLocationClicked(object? sender, EventArgs e)
    {
        if (!await EnsurePermissionAsync())
            return;

        SetBusy(true, "Getting location…");
        try
        {
            _cts = new CancellationTokenSource();
            var request = new GeolocationRequest(GeolocationAccuracy.Best, TimeSpan.FromSeconds(15));
            var location = await Geolocation.Default.GetLocationAsync(request, _cts.Token)
                           ?? await Geolocation.Default.GetLastKnownLocationAsync();

            if (location is null)
            {
                StatusLabel.Text = "No location available. Is GPS turned on?";
                return;
            }

            ShowLocation(location);
            StatusLabel.Text = "Location updated.";
        }
        catch (FeatureNotEnabledException)
        {
            StatusLabel.Text = "Location services are turned off. Turn them on in Android settings.";
        }
        catch (FeatureNotSupportedException)
        {
            StatusLabel.Text = "This device does not support GPS.";
        }
        catch (PermissionException)
        {
            StatusLabel.Text = "Location permission was denied.";
        }
        catch (Exception ex)
        {
            StatusLabel.Text = $"Could not get location: {ex.Message}";
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async void OnTrackClicked(object? sender, EventArgs e)
    {
        if (_isTracking)
        {
            StopTracking();
            return;
        }

        if (!await EnsurePermissionAsync())
            return;

        try
        {
            Geolocation.Default.LocationChanged += OnLocationChanged;
            var request = new GeolocationListeningRequest(GeolocationAccuracy.Best, TimeSpan.FromSeconds(2));
            var started = await Geolocation.Default.StartListeningForegroundAsync(request);
            if (!started)
            {
                Geolocation.Default.LocationChanged -= OnLocationChanged;
                StatusLabel.Text = "Could not start live tracking.";
                return;
            }

            _isTracking = true;
            TrackButton.Text = "Stop live tracking";
            StatusLabel.Text = "Live tracking… move around to see updates.";
        }
        catch (Exception ex)
        {
            Geolocation.Default.LocationChanged -= OnLocationChanged;
            StatusLabel.Text = $"Could not start tracking: {ex.Message}";
        }
    }

    private void OnLocationChanged(object? sender, GeolocationLocationChangedEventArgs e)
        => MainThread.BeginInvokeOnMainThread(() => ShowLocation(e.Location));

    private void StopTracking()
    {
        if (!_isTracking)
            return;

        Geolocation.Default.LocationChanged -= OnLocationChanged;
        Geolocation.Default.StopListeningForeground();
        _isTracking = false;
        TrackButton.Text = "Start live tracking";
        StatusLabel.Text = "Live tracking stopped.";
    }

    private async void OnOpenMapClicked(object? sender, EventArgs e)
    {
        if (_lastLocation is null)
            return;

        try
        {
            await Map.Default.OpenAsync(_lastLocation, new MapLaunchOptions { Name = "My location" });
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Maps", $"No maps app available: {ex.Message}", "OK");
        }
    }

    private async void OnDetailsClicked(object? sender, EventArgs e)
    {
        if (_lastLocation is null)
            return;

        await Shell.Current.GoToAsync(nameof(DetailsPage), new Dictionary<string, object>
        {
            ["Title"] = "Location details",
            ["Message"] = $"You were at {_lastLocation.Latitude:F6}, {_lastLocation.Longitude:F6} " +
                          $"at {_lastLocation.Timestamp.ToLocalTime():T}."
        });
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _cts?.Cancel();
        StopTracking();
    }

    private async Task<bool> EnsurePermissionAsync()
    {
        var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
        if (status != PermissionStatus.Granted)
            status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();

        if (status != PermissionStatus.Granted)
        {
            StatusLabel.Text = "Location permission is required. You can allow it in the app's Android settings.";
            return false;
        }
        return true;
    }

    private void ShowLocation(Location location)
    {
        _lastLocation = location;
        LatitudeLabel.Text = $"{location.Latitude:F6}";
        LongitudeLabel.Text = $"{location.Longitude:F6}";
        AccuracyLabel.Text = location.Accuracy is double acc ? $"± {acc:F0} m" : "–";
        AltitudeLabel.Text = location.Altitude is double alt ? $"{alt:F0} m" : "–";
        TimeLabel.Text = location.Timestamp.ToLocalTime().ToString("G");
        MapButton.IsEnabled = true;
        DetailsButton.IsEnabled = true;
    }

    private void SetBusy(bool busy, string? status = null)
    {
        Busy.IsRunning = Busy.IsVisible = busy;
        GetLocationButton.IsEnabled = !busy;
        if (status is not null)
            StatusLabel.Text = status;
    }
}
