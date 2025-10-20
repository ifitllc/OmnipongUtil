# OmnipongUtil - Tournament Data Scraper

A cross-platform .NET MAUI application for scraping tournament and player data from Omnipong.com and exporting it to Stadium TT format.

## Features

- **Cross-Platform**: Runs on Windows, macOS, iOS, and Android
- **Modern UI**: Clean, user-friendly interface built with .NET MAUI
- **MVVM Architecture**: Uses CommunityToolkit.Mvvm for clean separation of concerns
- **Web Scraping**: Automated data collection using Microsoft Playwright
- **Settings Management**: Configurable credentials and event mappings
- **Real-time Logging**: View scraping progress in real-time
- **Data Export**: Convert scraped data to Stadium TT CSV format

## Requirements

- .NET 9.0 SDK
- Visual Studio 2022 or VS Code with .NET MAUI workload
- Chrome/Chromium browser (for web scraping)

## Project Structure

```
OmnipongUtil/
├── Models/              # Data models
│   ├── Entry.cs        # Tournament entry data
│   ├── Player.cs       # Player profile data
│   ├── Settings.cs     # App settings
│   └── ...
├── ViewModels/         # MVVM ViewModels
│   ├── MainViewModel.cs
│   └── SettingsViewModel.cs
├── Views/              # XAML Views
│   └── SettingsPage.xaml
├── Helpers/            # Utility classes
│   ├── OmnipongScraper.cs  # Web scraping logic
│   ├── Utils.cs             # Data conversion utilities
│   └── Extensions.cs        # Extension methods
├── Services/           # Application services
│   └── SettingsService.cs
└── Converters/         # XAML value converters
    └── InvertedBoolConverter.cs
```

## Getting Started

### 1. Clone and Build

```bash
git clone <repository-url>
cd OmnipongUtil
dotnet restore
dotnet build
```

### 2. Configure Settings

Before using the app, configure your Omnipong credentials:

1. Launch the application
2. Navigate to the **Settings** tab
3. Enter your Omnipong username and password
4. (Optional) Configure Chrome executable path if not auto-detected
5. Review and modify event mappings as needed
6. Click **Save Settings**

### 3. Scrape Tournament Data

1. Go to the **Scraper** tab
2. Enter the tournament name (e.g., "January 2025")
3. Click **Scrape Data**
4. Monitor progress in the Activity Log
5. Once complete, click **Export to Stadium** to generate the CSV file

## Configuration

### Event Mappings

The app includes default event mappings between Omnipong and Stadium TT:

| Omnipong Event | Stadium Event      |
|----------------|-------------------|
| U1200          | u1200-rr          |
| U1400          | u1400-rr          |
| U1600          | u1600-rr          |
| U1900          | u1900             |
| U2100          | u2100-rr          |
| Open           | open-single-rr    |
| OSNGL          | open-single-rr    |

You can add, edit, or remove mappings in the Settings page.

### Settings File Location

Settings are stored in JSON format at:
- **Windows**: `%LOCALAPPDATA%\OmnipongUtil\settings.json`
- **macOS**: `~/Library/Application Support/OmnipongUtil/settings.json`
- **iOS/Android**: App-specific data directory

## Running the App

### Windows

```bash
dotnet build -f net9.0-windows10.0.19041.0
dotnet run -f net9.0-windows10.0.19041.0
```

### macOS

```bash
dotnet build -f net9.0-maccatalyst
dotnet run -f net9.0-maccatalyst
```

### Android

```bash
dotnet build -f net9.0-android
# Deploy to connected device or emulator
```

### iOS

```bash
dotnet build -f net9.0-ios
# Deploy using Xcode or paired Mac
```

## Dependencies

- **Microsoft.Maui.Controls** (9.0.90) - UI framework
- **CommunityToolkit.Maui** (12.2.0) - Additional UI controls
- **CommunityToolkit.Mvvm** (8.4.0) - MVVM helpers
- **Microsoft.Playwright** (1.55.0) - Web automation
- **Newtonsoft.Json** (13.0.4) - JSON serialization
- **CsvHelper** (33.1.0) - CSV file generation

## Architecture

The app follows the **MVVM (Model-View-ViewModel)** pattern:

- **Models**: Plain C# classes representing data structures
- **ViewModels**: Implement business logic and expose data/commands to views
- **Views**: XAML files defining the UI
- **Services**: Singleton/transient services for cross-cutting concerns

### Key Components

1. **OmnipongScraper**: Handles web scraping using Playwright
2. **SettingsService**: Manages persistent app settings
3. **Utils**: Converts scraped data to Stadium TT format
4. **Extensions**: Helper methods for data transformation

## Troubleshooting

### Playwright Installation

If web scraping fails, you may need to install Playwright browsers:

```bash
pwsh bin\Debug\net9.0-windows10.0.19041.0\win10-x64\playwright.ps1 install
```

### Build Errors

If you encounter build errors, try:

```bash
dotnet clean
dotnet restore
dotnet build
```

### Chrome Path Issues

If Chrome is not detected automatically:
1. Go to Settings
2. Manually enter the Chrome executable path:
   - **Windows**: `C:\Program Files\Google\Chrome\Application\chrome.exe`
   - **macOS**: `/Applications/Google Chrome.app/Contents/MacOS/Google Chrome`

## Contributing

Contributions are welcome! Please ensure all code follows the existing architecture and coding standards.

## License

[Specify your license here]

## Support

For issues and questions, please [create an issue](https://github.com/your-repo/issues).
