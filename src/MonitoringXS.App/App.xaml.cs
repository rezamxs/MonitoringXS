using System.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Xaml;
using MonitoringXS.App.Composition;
using MonitoringXS.App.ViewModels;
using MonitoringXS.App.Localization;
using MonitoringXS.Application;
using MonitoringXS.Core.Abstractions;
using MonitoringXS.Core.Models;
using Microsoft.Windows.Globalization;

namespace MonitoringXS.App;

public partial class App : Microsoft.UI.Xaml.Application
{
    private readonly ServiceProvider _services;
    private Window? _window;
    private bool _isShuttingDown;
    private bool _shutdownCompleted;

    public App()
    {
        InitializeComponent();
        UnhandledException += App_UnhandledException;
        _services = ConfigureServices();
        Localization.LanguageChanged += Localization_LanguageChanged;
    }

    public IServiceProvider Services => _services;

    protected override async void OnLaunched(LaunchActivatedEventArgs args)
    {
        IApplicationSettingsStore settingsStore =
            _services.GetRequiredService<IApplicationSettingsStore>();
        ApplicationSettingsLoadResult load;
        try
        {
            load = await settingsStore.LoadAsync(CancellationToken.None);
        }
        catch
        {
            load = new(
                ApplicationSettings.Default,
                false,
                false,
                "Settings storage is unavailable.");
        }

        LiveRefreshCadence cadence = _services.GetRequiredService<LiveRefreshCadence>();
        Localization.SetLanguage(load.Settings.Language);
        cadence.Update(load.Settings.LiveSamplingInterval);
        SettingsPageViewModel settingsViewModel =
            _services.GetRequiredService<SettingsPageViewModel>();
        settingsViewModel.Initialize(load);
        MonitoringRuntime runtime = _services.GetRequiredService<MonitoringRuntime>();
        _ = runtime.Start();
        MainWindow mainWindow = new(
            _services.GetRequiredService<MainWindowViewModel>(),
            load.Settings,
            _services.GetRequiredService<HistoryPageViewModel>(),
            _services.GetRequiredService<DiagnosticsPageViewModel>(),
            settingsViewModel,
            _services.GetRequiredService<IMonitoringSnapshotSource>(),
            runtime,
            cadence,
            Localization);
        _window = mainWindow;
        mainWindow.DeferDisposeToHost = true;
        _window.Closed += Window_Closed;
        _window.Activate();
        mainWindow.EnableResponsiveToolbar();
    }

    private async void Window_Closed(object sender, WindowEventArgs args)
    {
        if (!ReferenceEquals(sender, _window) || _shutdownCompleted)
        {
            return;
        }

        // Defer the final close until runtime shutdown and history flushing finish.
        args.Handled = true;
        if (_isShuttingDown)
        {
            return;
        }

        _isShuttingDown = true;
        Window closingWindow = (Window)sender;
        Localization.LanguageChanged -= Localization_LanguageChanged;
        try
        {
            await _services.GetRequiredService<MonitoringRuntime>()
                .StopAsync()
                .AsTask()
                .WaitAsync(TimeSpan.FromSeconds(10));
        }
        catch (Exception exception) when (exception is not OutOfMemoryException)
        {
            Trace.TraceError("Application runtime shutdown failed ({0}).", exception.GetType().Name);
        }

        try
        {
            (closingWindow as IDisposable)?.Dispose();
            await _services.DisposeAsync();
        }
        catch (Exception exception) when (exception is not OutOfMemoryException)
        {
            Trace.TraceError("Application shutdown cleanup failed ({0}).", exception.GetType().Name);
        }
        finally
        {
            _shutdownCompleted = true;
            _window = null;
            closingWindow.Closed -= Window_Closed;
            closingWindow.Close();
        }
    }

    private static void App_UnhandledException(object sender, Microsoft.UI.Xaml.UnhandledExceptionEventArgs args)
    {
        Trace.TraceError(
            "Unhandled UI exception ({0}).",
            args.Exception?.GetType().Name ?? "Unknown");
    }

    public LocalizationService Localization => _services.GetRequiredService<LocalizationService>();

    private void Localization_LanguageChanged(object? sender, LanguageChangedEventArgs args)
    {
        ApplicationLanguages.PrimaryLanguageOverride = args.Culture.Name;

        if (_window is not MainWindow oldWindow)
        {
            return;
        }

        string selectedNavigation = oldWindow.SelectedNavigationTag;
        MainWindow replacement = new(
            _services.GetRequiredService<MainWindowViewModel>(),
            _services.GetRequiredService<SettingsPageViewModel>().CurrentSettings,
            _services.GetRequiredService<HistoryPageViewModel>(),
            _services.GetRequiredService<DiagnosticsPageViewModel>(),
            _services.GetRequiredService<SettingsPageViewModel>(),
            _services.GetRequiredService<IMonitoringSnapshotSource>(),
            _services.GetRequiredService<MonitoringRuntime>(),
            _services.GetRequiredService<LiveRefreshCadence>(),
            Localization,
            selectedNavigation);
        _window = replacement;
        replacement.DeferDisposeToHost = true;
        replacement.Closed += Window_Closed;
        replacement.Activate();
        replacement.EnableResponsiveToolbar();
        oldWindow.Closed -= Window_Closed;
        oldWindow.DeferDisposeToHost = false;
        oldWindow.Close();
    }

    private static ServiceProvider ConfigureServices()
    {
        ServiceCollection services = new();
        services.AddLogging(builder =>
        {
            builder.AddDebug();
            builder.SetMinimumLevel(LogLevel.Information);
        });
        services.AddMonitoringXs();
        return services.BuildServiceProvider(validateScopes: true);
    }

}
