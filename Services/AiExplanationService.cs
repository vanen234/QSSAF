using QSSAFApp.Services.Models;

namespace QSSAFApp.Services;

public interface IAiExplanationService
{
    Task<string?> BuildExplanationAsync(ScanResult result);
}
// Creating the simple AI-Style explanation service which will be updated to include real AI models in furture updates
public class SimpleAiExplanationService : IAiExplanationService
{
    public Task<string?> BuildExplanationAsync(ScanResult r)
    {
        var parts = new List<string>
        {
            $"This URL was given a score of {r.Score}/100, categorised as {r.Category} risk."
        };

        if (r.IsLikelyPhishing == true)
            parts.Add("Several structural features resemble known phishing patterns.");
// This block is for furture uodates when the domain age can be retrieved from the internet to further boost the risk scoring

        if (r.DomainAgeDays is int days)
        {
            parts.Add(days < 90
                ? "The domain appears relatively new, which increases risk."
                : "The domain appears to have been registered for a longer period, which slightly reduces risk.");
        }

        if (r.Findings.Count > 0)
        {
            parts.Add($"The assessment is based on {r.Findings.Count} technical finding(s), including:");
            parts.Add(string.Join(" ", r.Findings.Select(f => f.Title + ".")));
        }

        var text = string.Join(" ", parts);
        return Task.FromResult<string?>(text);
    }
}
