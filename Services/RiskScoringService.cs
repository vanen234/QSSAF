using QSSAFApp.Services.Models;

namespace QSSAFApp.Services;

public class RiskScoringService
{
    // Dependencies for detecting phishing indicators, retrieving domain information and for generating AI-style readable assesments
    private readonly IPhishingDetector _phishing;
    private readonly IDomainInfoService _domainInfo;
    private readonly IAiExplanationService _ai;

    public RiskScoringService(
        IPhishingDetector phishing,
        IDomainInfoService domainInfo,
        IAiExplanationService ai)
    {
        _phishing = phishing;
        _domainInfo = domainInfo;
        _ai = ai;
    }

    public async Task<ScanResult> AssessAsync(string raw)
    {
        // Ensuring the url scanned or input into the system is converted into a valid URI
        var uri = Normalise(raw);


      // Initialising the result object that will be returned to the User interface
        var result = new ScanResult
        {
            Original = raw,
            FinalUri = uri.ToString()
        };
        // base numerical risk score that will be increased incrementally based on the findings after the analyses
        int score = 0;
        //collection of findings containing reasons why risk was assigned
        var findings = new List<ControlFinding>();
     // here we extract the hostname and normnalize it for analyses
        var host = uri.Host.ToLowerInvariant();

        if (!string.Equals(uri.Scheme, "https", StringComparison.OrdinalIgnoreCase))
        {
            score += 12;
            findings.Add(new ControlFinding(
                "Insecure protocol",
                "The URL does not use HTTPS, so traffic could potentially be intercepted or modified.",
                "QSSAF-HTTPS-001"));
        }

        if (host.EndsWith(".xyz") || host.EndsWith(".top") || host.EndsWith(".click"))
        {
            score += 25;
            findings.Add(new ControlFinding(
                "Suspicious top-level domain",
                "The domain uses a TLD that is frequently associated with abuse or low-reputation sites.",
                "QSSAF-TLD-001"));
        }

        if (uri.AbsoluteUri.Length > 120)
        {
            score += 10;
            findings.Add(new ControlFinding(
                "Very long URL",
                "Very long URLs can hide malicious parameters or obfuscate the true destination.",
                "QSSAF-LEN-001"));
        }

        try
        {
            var (isPhishing, signals) = await _phishing.AnalyseAsync(uri);
            result.IsLikelyPhishing = isPhishing;
            result.PhishingSignals = signals;

            if (isPhishing == true)
            {
                score += 35;
                score += Math.Min(20, (signals?.Count ?? 0) * 5);
                findings.Add(new ControlFinding(
                    "Phishing indicators detected",
                    string.Join(" ", signals),
                    "QSSAF-PHISH-001"));
            }
        }
        catch
        {
            //  This serves as a Fail-safe to ensure that the  phishing analysis failure will not crash the app
        }

        try
        {
            var ageDays = await _domainInfo.GetDomainAgeDaysAsync(host);
            result.DomainAgeDays = ageDays;

            if (ageDays is int days)
            {
                if (days < 30) score += 25;
                else if (days < 90) score += 15;
                else if (days < 180) score += 8;
                findings.Add(new ControlFinding(
                    "New domain",
                    $"The domain appears to be younger than 90 days ({days} days), which is common in abuse campaigns.",
                    "QSSAF-AGE-001"));
            }
        }
        catch
        {
        }
     // ensurinmg the scores fall between the ranges of 0-100
        if (score < 0) score = 0;
        if (score > 100) score = 100;
   // assigning final scores, categories and findings
        result.Score = score;
        result.Category = MapScoreToCategory(score);
        result.Findings = findings;

        try
        {
            result.AiExplanation = await _ai.BuildExplanationAsync(result);
        }
        catch
        {
            result.AiExplanation = null;
        }

        return result;
    }
   // mapping the scores into categories so users can understand
    private static string MapScoreToCategory(int score)
    {
        if (score >= 80) return "High";
        if (score >= 60) return "Elevated";
        if (score >= 40) return "Moderate";
        return "Low";
    }

    private static Uri Normalise(string raw)
    {
        if (!raw.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            raw = "http://" + raw;
        return new Uri(raw);
    }
}
