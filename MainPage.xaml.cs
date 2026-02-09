namespace QSSAFApp;
public partial class MainPage : ContentPage
{
    readonly IServiceProvider _sp;
    public MainPage(IServiceProvider sp){ InitializeComponent(); _sp = sp; }
    private async void OnScanClicked(object s, EventArgs e){ await Navigation.PushAsync(_sp.GetRequiredService<QSSAFApp.Pages.ScanPage>()); }
    private async void OnHistoryClicked(object s, EventArgs e){ await Navigation.PushAsync(_sp.GetRequiredService<QSSAFApp.Pages.HistoryPage>()); }
}
