using QSSAFApp.Services.Models;

namespace QSSAFApp.Pages;

public partial class ResultPage : ContentPage
{
    private readonly ScanResult _result;

    public ResultPage(ScanResult result)
    {
        InitializeComponent();
        _result = result;
        Populate();
    }

    private void Populate()
    {
        UrlLabel.Text = _result.FinalUri;
        ScoreLabel.Text = $"{_result.Score} / 100";

        var category = GetCategory(_result.Score);
        CategoryLabel.Text = category;

        if (_result.Score >= 80)
        {
            OverviewLabel.Text = "This result indicates a high level of risk. You should not interact with this URL, especially not with credentials or sensitive data.";
        }
        else if (_result.Score >= 60)
        {
            OverviewLabel.Text = "This URL presents an elevated risk. Proceed only with caution and avoid entering sensitive information.";
        }
        else if (_result.Score >= 40)
        {
            OverviewLabel.Text = "This URL has some risk indicators. Basic browsing may be acceptable, but treat any prompts for login, downloads, or payments with caution.";
        }
        else
        {
            OverviewLabel.Text = "This URL appears to be relatively low risk based on the checks performed. However, no automated assessment can be fully guaranteed.";
        }
    }

    private static string GetCategory(int score)
    {
        if (score >= 80) return "High";
        if (score >= 60) return "Elevated";
        if (score >= 40) return "Moderate";
        return "Low";
    }

    private async void OnExplainClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new ExplainPage(_result));
    }

    private async void OnBackClicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private async void OnOpenUrlClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_result?.FinalUri))
        {
            await DisplayAlert("Invalid URL",
                "No valid URL is associated with this scan.", "OK");
            return;
        }

        if (!Uri.TryCreate(_result.FinalUri, UriKind.Absolute, out var uri))
        {
            await DisplayAlert("Invalid URL",
                "The scanned value could not be parsed as a valid URL.", "OK");
            return;
        }

        try
        {
            await Launcher.OpenAsync(uri);
        }
        catch (Exception)
        {
            await DisplayAlert("Unable to open link",
                "Your device could not open this URL. Please try again.",
                "OK");
        }
    }

}
