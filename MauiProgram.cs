using ZXing.Net.Maui;
using ZXing.Net.Maui.Controls;
using QSSAFApp.Services;

namespace QSSAFApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var b = MauiApp.CreateBuilder();

        b.UseMauiApp<App>()
         .UseBarcodeReader()
         .ConfigureFonts(f =>
         {
             f.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
             f.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
         });

        // Core services
        b.Services.AddSingleton<ScanLogService>();
        b.Services.AddSingleton<UrlAnalysisService>();
        b.Services.AddSingleton<ReputationService>();
        b.Services.AddSingleton<RiskScoringService>();

        // New analysis services
        b.Services.AddSingleton<IPhishingDetector, SimplePhishingDetector>();
        b.Services.AddSingleton<IDomainInfoService, StubDomainInfoService>();
        b.Services.AddSingleton<IAiExplanationService, SimpleAiExplanationService>();

        // Pages
        b.Services.AddSingleton<MainPage>();
        b.Services.AddTransient<Pages.ScanPage>();
        b.Services.AddTransient<Pages.ResultPage>();
        b.Services.AddTransient<Pages.HistoryPage>();
        b.Services.AddTransient<Pages.ExplainPage>();

        return b.Build();
    }
}
