using System.Net;
using System.Text.RegularExpressions;

namespace QSSAFApp.Services;

public interface IPhishingDetector
{
    Task<(bool? isPhishing, List<string> signals)> AnalyseAsync(Uri uri);
}
// this block implements a phishing detector based on the content of the link, specific text used and overrall heurisiitics 
public class SimplePhishingDetector : IPhishingDetector
{
    public Task<(bool? isPhishing, List<string> signals)> AnalyseAsync(Uri uri)
    {
        var signals = new List<string>();
        var host = uri.Host.ToLowerInvariant();
        var path = uri.AbsolutePath.ToLowerInvariant();

        if (host.Contains("login") || host.Contains("secure") || host.Contains("verify"))
            signals.Add("Host contains phishing-related keywords (login/secure/verify).");

        if (path.Contains("update") || path.Contains("password") || path.Contains("account"))
            signals.Add("Path suggests credential or account manipulation.");

        if (host.Split('.').Length > 4)
            signals.Add("Very deep subdomain structure, often used in phishing.");

        if (Regex.IsMatch(host, @"\d{2,}\.\d{2,}\.\d{2,}"))
            signals.Add("Host looks like an IP-style pattern, which is unusual for legitimate brands.");

        bool? isPhishing = signals.Count > 0 ? true : (bool?)null;
        return Task.FromResult((isPhishing, signals));
    }
}
