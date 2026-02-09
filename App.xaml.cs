namespace QSSAFApp;

public partial class App : Application
{
    private readonly MainPage _mainPage;
    private readonly Services.ScanLogService _log;

    public App(MainPage mainPage, Services.ScanLogService log)
    {
        InitializeComponent();
        _mainPage = mainPage;
        _log = log;

        // Load history 
        _ = _log.LoadAsync();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new NavigationPage(_mainPage));
    }
}
