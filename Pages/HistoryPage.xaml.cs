using QSSAFApp.Services;
namespace QSSAFApp.Pages;
public partial class HistoryPage : ContentPage
{
    readonly ScanLogService _log;
    public HistoryPage(ScanLogService log){ InitializeComponent(); _log = log; BindingContext = _log.Items; }
    async void OnExportClicked(object s, EventArgs e){
        var path = await _log.ExportCsvAsync();
        await DisplayAlert("Exported",$"CSV saved to:\n{path}","OK");
    }
}
