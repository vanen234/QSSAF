using QSSAFApp.Services;
using QSSAFApp.Services.Models;
using ZXing.Net.Maui;

namespace QSSAFApp.Pages;

public partial class ScanPage : ContentPage
{
    private readonly RiskScoringService? _risk;
    private readonly ScanLogService _log;

    public ScanPage(RiskScoringService? risk, ScanLogService log)
    {
        InitializeComponent();
        _risk = risk;
        _log = log;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var status = await Permissions.CheckStatusAsync<Permissions.Camera>();
        if (status != PermissionStatus.Granted)
            status = await Permissions.RequestAsync<Permissions.Camera>();

        if (status == PermissionStatus.Granted)
        {
            CameraView.IsDetecting = true;
            StatusLabel.Text = "Point the camera at a QR code.";
        }
        else
        {
            CameraView.IsDetecting = false;
            StatusLabel.Text = "Camera permission denied. You can still paste a URL below.";
        }
    }

    private async void OnAssessClicked(object? sender, EventArgs e)
    {
        var text = UrlEntry?.Text?.Trim();
        if (string.IsNullOrWhiteSpace(text))
        {
            await DisplayAlert("Input needed", "Please paste a URL or scan a QR code.", "OK");
            return;
        }

        await AssessAndNavigateAsync(text);
    }

    private void OnBarcodeDetected(object? sender, BarcodeDetectionEventArgs e)
    {
        var value = e.Results?.FirstOrDefault()?.Value;
        if (string.IsNullOrWhiteSpace(value))
            return;

        MainThread.BeginInvokeOnMainThread(async () =>
        {
            CameraView.IsDetecting = false;
            StatusLabel.Text = "QR code detected. Analysing...";
            await AssessAndNavigateAsync(value);
        });
    }

    private async Task AssessAndNavigateAsync(string raw)
    {
        ScanResult analysis;
        if (_risk != null)
        {
            analysis = await _risk.AssessAsync(raw);
        }
        else
        {
            analysis = new ScanResult
            {
                Original = raw,
                FinalUri = raw.StartsWith("http", StringComparison.OrdinalIgnoreCase) ? raw : $"http://{raw}",
                Score = 70,
                Category = "Medium",
                Findings = new() { new ControlFinding("Placeholder", "Risk service not wired; placeholder score.", "QSSAF-PLH") }
            };
        }

        await _log.AddAsync(analysis);
        await Navigation.PushAsync(new ResultPage(analysis));
    }
}
