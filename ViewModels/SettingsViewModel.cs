using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OmnipongUtil.Models;
using OmnipongUtil.Services;
using System.Collections.ObjectModel;

namespace OmnipongUtil.ViewModels
{
    public partial class SettingsViewModel : ObservableObject
    {
        private readonly SettingsService _settingsService;

        [ObservableProperty]
        private string username = string.Empty;

        [ObservableProperty]
        private string password = string.Empty;

        [ObservableProperty]
        private string chromePath = string.Empty;

        [ObservableProperty]
        private LogLevel selectedLogLevel = LogLevel.Info;

        public List<LogLevel> LogLevels { get; } = new List<LogLevel>
        {
            LogLevel.Debug,
            LogLevel.Info,
            LogLevel.Warning,
            LogLevel.Error
        };

        [ObservableProperty]
        private ObservableCollection<EventMapping> eventMappings = new();

        [ObservableProperty]
        private string newOmnipongEvent = string.Empty;

        [ObservableProperty]
        private string newStadiumEvent = string.Empty;

        public SettingsViewModel(SettingsService settingsService)
        {
            _settingsService = settingsService;
            LoadSettings();
        }

        public void LoadSettings()
        {
            var settings = _settingsService.LoadSettings();
            Username = settings.OmnipongUsername;
            Password = settings.OmnipongPassword;
            ChromePath = settings.ChromePath;
            SelectedLogLevel = settings.MinimumLogLevel;

            EventMappings.Clear();
            foreach (var mapping in settings.EventMappings)
            {
                EventMappings.Add(new EventMapping
                {
                    OmnipongEvent = mapping.Key,
                    StadiumEvent = mapping.Value
                });
            }
            
            // Also update the static Utils.EventMappings
            Helpers.Utils.EventMappings = settings.EventMappings;
        }

        [RelayCommand]
        private async Task SaveSettings()
        {
            try
            {
                var settings = new Settings
                {
                    OmnipongUsername = Username,
                    OmnipongPassword = Password,
                    ChromePath = ChromePath,
                    MinimumLogLevel = SelectedLogLevel,
                    EventMappings = EventMappings.ToDictionary(
                        em => em.OmnipongEvent,
                        em => em.StadiumEvent
                    )
                };

                _settingsService.SaveSettings(settings);
                
                // Update the Utils static event mappings
                Helpers.Utils.EventMappings = settings.EventMappings;
                
                if (Application.Current?.MainPage != null)
                {
                    await Application.Current.MainPage.DisplayAlert("Success", "Settings saved successfully!", "OK");
                }
            }
            catch (Exception ex)
            {
                if (Application.Current?.MainPage != null)
                {
                    await Application.Current.MainPage.DisplayAlert("Error", $"Failed to save settings: {ex.Message}", "OK");
                }
            }
        }

        [RelayCommand]
        private async Task AddEventMapping()
        {
            if (!string.IsNullOrWhiteSpace(NewOmnipongEvent) && !string.IsNullOrWhiteSpace(NewStadiumEvent))
            {
                // Check for duplicates
                if (EventMappings.Any(m => m.OmnipongEvent.Equals(NewOmnipongEvent, StringComparison.OrdinalIgnoreCase)))
                {
                    if (Application.Current?.MainPage != null)
                    {
                        await Application.Current.MainPage.DisplayAlert("Duplicate", 
                            $"An event mapping for '{NewOmnipongEvent}' already exists.", "OK");
                    }
                    return;
                }

                EventMappings.Add(new EventMapping
                {
                    OmnipongEvent = NewOmnipongEvent,
                    StadiumEvent = NewStadiumEvent
                });

                NewOmnipongEvent = string.Empty;
                NewStadiumEvent = string.Empty;
            }
            else
            {
                if (Application.Current?.MainPage != null)
                {
                    await Application.Current.MainPage.DisplayAlert("Invalid Input", 
                        "Please enter both Omnipong and Stadium event names.", "OK");
                }
            }
        }

        [RelayCommand]
        private async Task RemoveEventMapping(EventMapping mapping)
        {
            if (mapping == null) return;

            // Ask for confirmation
            bool confirm = false;
            
            if (Application.Current?.MainPage != null)
            {
                confirm = await Application.Current.MainPage.DisplayAlert("Confirm Delete", 
                    $"Delete mapping: {mapping.OmnipongEvent} → {mapping.StadiumEvent}?", "Delete", "Cancel");
            }
            else
            {
                // If no main page, just delete without confirmation
                confirm = true;
            }

            if (confirm)
            {
                EventMappings.Remove(mapping);
            }
        }

        [RelayCommand]
        private async Task BrowseChromePath()
        {
            // Note: File picker is platform-specific and may need additional implementation
            // For now, user will need to manually enter the path
            if (Application.Current?.MainPage != null)
            {
                await Application.Current.MainPage.DisplayAlert("Info", 
                    "Please enter the Chrome executable path manually.\n\nExample paths:\nWindows: C:\\Program Files\\Google\\Chrome\\Application\\chrome.exe\nmacOS: /Applications/Google Chrome.app/Contents/MacOS/Google Chrome", 
                    "OK");
            }
        }

        [RelayCommand]
        private async Task ResetToDefaults()
        {
            bool confirm = true;
            if (Application.Current?.MainPage != null)
            {
                confirm = await Application.Current.MainPage.DisplayAlert("Confirm Reset", 
                    "This will reset event mappings to default values. Your credentials will not be affected.\n\nContinue?", 
                    "Reset", "Cancel");
            }

            if (confirm)
            {
                EventMappings.Clear();
                
                // Add default mappings
                var defaultMappings = new Dictionary<string, string>
                {
                    { "U1200", "u1200-rr"},
                    { "U1400", "u1400-rr"},
                    { "U1600", "u1600-rr"},
                    { "U1900", "u1900"},
                    { "U2100", "u2100-rr"},
                    { "Open",  "open-single-rr"},
                    { "OSNGL", "open-single-rr"}
                };

                foreach (var mapping in defaultMappings)
                {
                    EventMappings.Add(new EventMapping
                    {
                        OmnipongEvent = mapping.Key,
                        StadiumEvent = mapping.Value
                    });
                }

                if (Application.Current?.MainPage != null)
                {
                    await Application.Current.MainPage.DisplayAlert("Success", 
                        "Event mappings reset to defaults. Click 'Save Settings' to persist changes.", "OK");
                }
            }
        }
    }
}
