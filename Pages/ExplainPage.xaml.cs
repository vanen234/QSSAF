using QSSAFApp.Services.Models;

namespace QSSAFApp.Pages;

public partial class ExplainPage : ContentPage
{
    private readonly ScanResult _result;

    public ExplainPage(ScanResult result)
    {
        InitializeComponent();
        _result = result;
        Populate();
    }

    private void Populate()
    {
        RiskScoreLabel.Text = $"{_result.Score} / 100";

        var category = GetCategory(_result.Score);
        CategoryLabel.Text = category;

        SummaryLabel.Text = BuildSummary(_result);
        FindingsList.ItemsSource = _result.Findings;
    }

    private static string GetCategory(int score)
    {
        if (score >= 80) return "High";
        if (score >= 60) return "Elevated";
        if (score >= 40) return "Moderate";
        return "Low";
    }

    private static string BuildSummary(ScanResult r)
    {
        var score = r.Score;
        var category = GetCategory(score);
        var findingsCount = r.Findings?.Count ?? 0;

        string severity;
        if (score >= 80)
            severity = "very high";
        else if (score >= 60)
            severity = "elevated";
        else if (score >= 40)
            severity = "moderate";
        else
            severity = "low";

        var main = $"This URL has been assessed as {category} risk with a score of {score} out of 100, indicating {severity} likelihood of harmful behaviour.";

        string findingsText;
        if (findingsCount == 0)
        {
            findingsText = "No specific technical findings were flagged, but general heuristics still apply.";
        }
        else
        {
            findingsText = findingsCount == 1
                ? "One key finding contributed to this score."
                : $"{findingsCount} key findings contributed to this score.";
        }

        return $"{main} {findingsText} You should treat this assessment as guidance and, for higher scores, avoid entering credentials or sensitive information on this site.";
    }

    private async void OnBackClicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
