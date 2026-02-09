using System;
using System.Collections.Generic;

namespace QSSAFApp.Services.Models;

public class ScanResult
{
    public string Original { get; set; } = "";
    public string FinalUri { get; set; } = "";
    public int Score { get; set; }
    public string Category { get; set; } = "Unknown";
    public List<ControlFinding> Findings { get; set; } = new();

    // This shows in the history page when this scan was performed 
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    // These blocks are optional fields for extended analysis in furture updates
    public bool? IsLikelyPhishing { get; set; }
    public int? DomainAgeDays { get; set; }
    public List<string> PhishingSignals { get; set; } = new();
    public string? AiExplanation { get; set; }
}

public class ControlFinding
{
    public string Title { get; set; }
    public string Description { get; set; }
    public string ControlId { get; set; }

    public ControlFinding(string title, string description, string controlId)
    {
        Title = title;
        Description = description;
        ControlId = controlId;
    }
}
