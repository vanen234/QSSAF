using System.Text;
using System.Text.Json;
using QSSAFApp.Services.Models;

namespace QSSAFApp.Services
{
    public class ScanLogService
    {
        private readonly SemaphoreSlim _gate = new(1,1);
        private readonly string _path;
        private readonly JsonSerializerOptions _json = new()
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        public IList<ScanResult> Items { get; } = new List<ScanResult>();

        public ScanLogService()
        {
            var folder = FileSystem.Current.AppDataDirectory;
            _path = Path.Combine(folder, "qssaf_history.json");
        }

        public async Task LoadAsync()
        {
            await _gate.WaitAsync();
            try
            {
                if (File.Exists(_path))
                {
                    var json = await File.ReadAllTextAsync(_path);
                    var list = JsonSerializer.Deserialize<List<ScanResult>>(json, _json) ?? new();
                    Items.Clear();
                    foreach (var item in list.OrderByDescending(x => x.Timestamp))
                        Items.Add(item);
                }
            }
            finally { _gate.Release(); }
        }

        public async Task SaveAsync()
        {
            await _gate.WaitAsync();
            try
            {
                var json = JsonSerializer.Serialize(Items, _json);
                await File.WriteAllTextAsync(_path, json, Encoding.UTF8);
            }
            finally { _gate.Release(); }
        }

        public async Task AddAsync(ScanResult result)
        {
            Items.Insert(0, result);
            await SaveAsync();
        }

        public async Task<string> ExportCsvAsync()
        {
            var folder = FileSystem.Current.AppDataDirectory;
            var path = Path.Combine(folder, $"qssaf_export_{DateTime.UtcNow:yyyyMMdd_HHmmss}.csv");

            var sb = new StringBuilder();
            sb.AppendLine("Timestamp,FinalUri,Score,Category,Findings");

            foreach (var r in Items)
            {
                var findings = string.Join(" | ", r.Findings.Select(f => $"{f.ControlId}:{f.Title}"));
                static string Esc(string s) => "\"" + s.Replace("\"","\"\"") + "\"";
                sb.AppendLine(string.Join(",", new[]{
                    Esc(r.Timestamp.ToString("u")),
                    Esc(r.FinalUri),
                    r.Score.ToString(),
                    Esc(r.Category),
                    Esc(findings)
                }));
            }

            await File.WriteAllTextAsync(path, sb.ToString());
            return path;
        }
    }
}
