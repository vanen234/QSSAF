using System.Text.RegularExpressions;
using QSSAFApp.Services.Models;
namespace QSSAFApp.Services
{
    public class UrlAnalysisService
    {
        private static readonly Regex IpRegex = new(@"^https?://\d+\.\d+\.\d+\.\d+", RegexOptions.IgnoreCase);
        // cHecking if the link contains shorteners to hide the destination, this shows potential phishing 
        private static readonly string[] Shorteners = new[] { "bit.ly", "t.co", "tinyurl.com", "goo.gl", "is.gd", "buff.ly" };
        //  adding htps if the link isn't secure (no https)
        public bool TryNormalize(string input, out Uri uri)
        {
            if (!input.StartsWith("http", StringComparison.OrdinalIgnoreCase)) input = "http://" + input;
            return Uri.TryCreate(input, UriKind.Absolute, out uri!);
        }
        // block for furture updates
        public (double Score, List<ControlFinding> Findings) CheckSyntax(Uri uri)
        {
            var findings = new List<ControlFinding>(); double score = 1.0;
            if (IpRegex.IsMatch(uri.ToString())) { findings.Add(new("Suspicious host", "URL uses a raw IP address", "QSSAF-URL-01")); score -= 0.25; }
            var hostParts = uri.Host.Split('.'); if (hostParts.Length > 4) { findings.Add(new("Many subdomains", "Potentially obfuscated host", "QSSAF-URL-03")); score -= 0.1; }
            if (Shorteners.Any(s => uri.Host.EndsWith(s, StringComparison.OrdinalIgnoreCase))) { findings.Add(new("Shortened link", "Destination hidden via shortener", "QSSAF-URL-02")); score -= 0.2; }
            return (Math.Clamp(score, 0, 1), findings);
        }
    }
}
