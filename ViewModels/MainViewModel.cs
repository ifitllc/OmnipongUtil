using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OmnipongUtil.Helpers;
using OmnipongUtil.Models;
using OmnipongUtil.Services;
using System.Collections.ObjectModel;

#if WINDOWS
using Microsoft.Maui.Controls.PlatformConfiguration;
#endif

namespace OmnipongUtil.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly SettingsService _settingsService;

        [ObservableProperty]
        private string tournamentName = string.Empty;

        [ObservableProperty]
        private ObservableCollection<string> logMessages = new();

        [ObservableProperty]
        private bool isScraping = false;

        [ObservableProperty]
        private bool canExport = false;

        private List<Models.Entry> scrapedEntries = new();
        private List<Player> scrapedPlayers = new();

        public MainViewModel(SettingsService settingsService)
        {
            _settingsService = settingsService;
            LoadLastTournamentName();
            
            // Add initial log message to verify logging is working
            AddLog("Application started", LogLevel.Info);
        }

        private void LoadLastTournamentName()
        {
            var settings = _settingsService.LoadSettings();
            if (!string.IsNullOrWhiteSpace(settings.LastTournamentName))
            {
                TournamentName = settings.LastTournamentName;
            }
        }

        private void SaveTournamentName()
        {
            var settings = _settingsService.LoadSettings();
            settings.LastTournamentName = TournamentName;
            _settingsService.SaveSettings(settings);
        }

        [RelayCommand]
        private async Task StartScrape()
        {
            if (string.IsNullOrWhiteSpace(TournamentName))
            {
                await Application.Current?.MainPage?.DisplayAlert("Error", "Please enter a tournament name", "OK");
                return;
            }

            // Save tournament name for next session
            SaveTournamentName();

            var settings = _settingsService.LoadSettings();
            if (string.IsNullOrWhiteSpace(settings.OmnipongUsername) || string.IsNullOrWhiteSpace(settings.OmnipongPassword))
            {
                await Application.Current?.MainPage?.DisplayAlert("Error", "Please configure Omnipong credentials in Settings", "OK");
                return;
            }

            IsScraping = true;
            CanExport = false;
            LogMessages.Clear();
            scrapedEntries.Clear();
            scrapedPlayers.Clear();

            try
            {
                AddLog($"Starting scrape for tournament: {TournamentName}", LogLevel.Info);
                AddLog($"Tournament name saved for next session", LogLevel.Debug);
                AddLog($"Initializing web scraper...", LogLevel.Debug);

                // Create scraper instance
                var scraper = new OmnipongScraper(TournamentName, settings);
                scraper.ProgressUpdated += Scraper_ProgressUpdated;

                AddLog("Scraper initialized, starting data collection...", LogLevel.Debug);

                // Run the scraping operation - don't wrap async in Task.Run
                var (entries, players) = await scraper.Run();

                scrapedEntries = entries;
                scrapedPlayers = players;

                AddLog($"Scraping completed! Found {entries.Count} entries and {players.Count} players", LogLevel.Info);
                CanExport = entries.Count > 0 && players.Count > 0;
            }
            catch (Exception ex)
            {
                AddLog($"Error during scraping: {ex.Message}", LogLevel.Error);
                AddLog($"Error details: {ex.GetType().Name}", LogLevel.Error);
                if (ex.InnerException != null)
                {
                    AddLog($"Inner error: {ex.InnerException.Message}", LogLevel.Error);
                }
                AddLog($"Stack trace: {ex.StackTrace}", LogLevel.Debug);
                await Application.Current?.MainPage?.DisplayAlert("Error", $"Scraping failed: {ex.Message}", "OK");
            }
            finally
            {
                IsScraping = false;
            }
        }

        [RelayCommand]
        private async Task ExportData()
        {
            if (!scrapedEntries.Any() || !scrapedPlayers.Any())
            {
                await Application.Current?.MainPage?.DisplayAlert("Error", "No data to export", "OK");
                return;
            }

            try
            {
                AddLog("Preparing data for export...", LogLevel.Debug);
                
                var settings = _settingsService.LoadSettings();
                var utils = new Utils();

                // Update event mappings in Utils
                Utils.EventMappings = settings.EventMappings;

                // Generate filename with timestamp
                string timestamp = DateTime.Now.ToString("yyyyMMdd");
                string defaultFileName = $"stadium-import-{timestamp}.csv";

                AddLog($"Suggested filename: {defaultFileName}", LogLevel.Debug);

                // Let user pick a save location
                string? exportPath = null;

#if WINDOWS
                // For Windows, use file save dialog
                try
                {
                    var picker = new Windows.Storage.Pickers.FileSavePicker();
                    picker.SuggestedStartLocation = Windows.Storage.Pickers.PickerLocationId.DocumentsLibrary;
                    picker.FileTypeChoices.Add("CSV Files", new List<string> { ".csv" });
                    picker.SuggestedFileName = defaultFileName;

                    // Get the current window
                    var hwnd = ((MauiWinUIWindow)Application.Current.Windows[0].Handler.PlatformView).WindowHandle;
                    WinRT.Interop.InitializeWithWindow.Initialize(picker, hwnd);

                    var file = await picker.PickSaveFileAsync();
                    if (file != null)
                    {
                        exportPath = file.Path;
                    }
                }
                catch (Exception ex)
                {
                    AddLog($"File picker error: {ex.Message}", LogLevel.Warning);
                    // Fallback to default location
                    exportPath = Path.Combine(FileSystem.AppDataDirectory, defaultFileName);
                }
#else
                // For other platforms, use default location in app data directory
                exportPath = Path.Combine(FileSystem.AppDataDirectory, defaultFileName);
#endif

                if (string.IsNullOrEmpty(exportPath))
                {
                    AddLog("Export cancelled by user", LogLevel.Info);
                    return;
                }

                AddLog($"Generating CSV file at: {exportPath}", LogLevel.Debug);
                
                // Generate export file with logging callback
                utils.GenerateStadiumImport(scrapedEntries, scrapedPlayers, exportPath, (message) =>
                {
                    AddLog(message, LogLevel.Debug);
                });

                AddLog($"Export completed successfully!", LogLevel.Info);
                AddLog($"File saved to: {exportPath}", LogLevel.Info);
                
                if (Application.Current?.MainPage != null)
                {
                    await Application.Current.MainPage.DisplayAlert("Success", 
                        $"Data exported successfully!\n\nFile: {Path.GetFileName(exportPath)}\nLocation: {Path.GetDirectoryName(exportPath)}", "OK");
                }
            }
            catch (Exception ex)
            {
                AddLog($"Export error: {ex.Message}", LogLevel.Error);
                if (Application.Current?.MainPage != null)
                {
                    await Application.Current.MainPage.DisplayAlert("Error", $"Export failed: {ex.Message}", "OK");
                }
            }
        }

        [RelayCommand]
        private async Task NavigateToSettings()
        {
            await Shell.Current.GoToAsync("//SettingsPage");
        }

        private void Scraper_ProgressUpdated(object? sender, ProgressEventArgs e)
        {
            AddLog(e.Message, e.Level);
        }

        private void AddLog(string message, LogLevel level = LogLevel.Info)
        {
            // Ensure we're on the main thread before accessing settings
            MainThread.BeginInvokeOnMainThread(() =>
            {
                // Load settings to get minimum log level
                var settings = _settingsService.LoadSettings();
                
                // Only add log if the message level is at or above the minimum
                if (level >= settings.MinimumLogLevel)
                {
                    string levelPrefix = level switch
                    {
                        LogLevel.Debug => "[DEBUG]",
                        LogLevel.Info => "[INFO]",
                        LogLevel.Warning => "[WARN]",
                        LogLevel.Error => "[ERROR]",
                        _ => ""
                    };
                    
                    var logMessage = $"[{DateTime.Now:HH:mm:ss}] {levelPrefix} {message}";
                    LogMessages.Add(logMessage);
                }
            });
        }
    }
}
