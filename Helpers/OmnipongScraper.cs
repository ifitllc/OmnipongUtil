using Microsoft.Playwright;
using OmnipongUtil.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OmnipongUtil.Helpers
{
    public class OmnipongScraper : NotifyProgress<ProgressEventArgs>
    {
        private string _tournament;
        private Utils utils;
        private Settings _settings;

        public OmnipongScraper(string tournament, Settings settings)
        {
            _tournament = tournament;
            _settings = settings;
            utils = new Utils();
        }

        public async Task<(List<Models.Entry> entries, List<Player> players)> Run()
        {
            OnProgressUpdated(new ProgressEventArgs("Checking credentials...", LogLevel.Debug));
            
            string? uid = _settings.OmnipongUsername;
            string? pwd = _settings.OmnipongPassword;

            if (string.IsNullOrEmpty(uid) || string.IsNullOrEmpty(pwd))
            {
                OnProgressUpdated(new ProgressEventArgs("Missing omnipong username or password", LogLevel.Error));
                return (new List<Models.Entry>(), new List<Player>());
            }

            OnProgressUpdated(new ProgressEventArgs("Configuring browser options...", LogLevel.Debug));
            
#if DEBUG
            // In debug mode, show the browser window
            bool headless = false;
            string[] args = Array.Empty<string>();
            OnProgressUpdated(new ProgressEventArgs("Debug mode: Browser window will be visible", LogLevel.Info));
#else
            // In release mode, run headless
            bool headless = true;
            string[] args = new[] { "--headless=new" };
#endif
            
            var option = new BrowserTypeLaunchOptions { Headless = headless, SlowMo = 100, Args = args };
            if (!string.IsNullOrEmpty(_settings.ChromePath))
            {
                option.ExecutablePath = _settings.ChromePath;
                OnProgressUpdated(new ProgressEventArgs($"Using Chrome at: {_settings.ChromePath}", LogLevel.Debug));
            }

            string tournamentName = _tournament;
            OnProgressUpdated(new ProgressEventArgs($"Searching for tournament: {tournamentName}", LogLevel.Info));

            try
            {
                OnProgressUpdated(new ProgressEventArgs("Initializing Playwright...", LogLevel.Debug));
                using (var pw = await Playwright.CreateAsync())
                {
                    OnProgressUpdated(new ProgressEventArgs("Launching browser...", LogLevel.Debug));
                    var browser = await pw.Chromium.LaunchAsync(option);
                    
                    OnProgressUpdated(new ProgressEventArgs("Creating new page...", LogLevel.Debug));
                    var page = await browser.NewPageAsync();

                    List<Models.Entry> entries = new List<Models.Entry>();
                    List<Player> players = new List<Player>();

                    #region login
                    OnProgressUpdated(new ProgressEventArgs("Navigating to Omnipong login page...", LogLevel.Info));
                    await page.GotoAsync("https://omnipong.com/directors.asp?d=1");
                    
                    OnProgressUpdated(new ProgressEventArgs("Finding login form...", LogLevel.Debug));
                    var uidElem = page.Locator(@"input[name=""Login_Id""]");
                    var pwdElem = page.Locator(@"input[name=""Password""]");
                    var btnElem = page.Locator(@"input[type='submit'][value='Log In']");

                    OnProgressUpdated(new ProgressEventArgs("Entering credentials...", LogLevel.Debug));
                    await uidElem.FillAsync(uid);
                    await pwdElem.FillAsync(pwd);

                await btnElem.ClickAsync();
                OnProgressUpdated(new ProgressEventArgs($"Logged in {uid}", LogLevel.Info));
                #endregion

                #region <<navigate to tournament>>
                var linkElement = page.Locator("a", new PageLocatorOptions { HasTextString = tournamentName });
                if (linkElement == null)
                {
                    OnProgressUpdated(new ProgressEventArgs("Failed to find the tournament", LogLevel.Error));
                    return (new List<Models.Entry>(), new List<Player>());
                }

                await linkElement.ClickAsync();

                var playersBtn = page.Locator("input[type='submit'][class='menu'][value='Players']");
                playersBtn?.ClickAsync();
                await page.WaitForTimeoutAsync(500);

                #endregion

                // Get all the options within the select element
                var options = page.Locator("select.players option");
                int optionCount = await options.CountAsync();
                for (int i = 0; i < optionCount; i++)
                {
                    await options.Nth(i).ClickAsync();
                    await page.WaitForTimeoutAsync(500);
                    // now read 

                    var playerEntry = await ParseSummaryPage(page);
                    if (playerEntry != null)
                    {
                        entries.Add(playerEntry);
                    }

                    //click on profile
                    var profileBtn = page.Locator("input[type='submit'][class='menu'][value='Profile']");
                    profileBtn?.ClickAsync();
                    await page.WaitForTimeoutAsync(500);

                    Player? playerPrfile = await ParseProfilePage(page, playerEntry?.PlayerName);
                    if (playerPrfile != null) players.Add(playerPrfile);

                    var backBtn = page.Locator("input[type='submit'][class='menu2'][value='Back']");
                    backBtn?.ClickAsync();
                    await page.WaitForTimeoutAsync(500);
                }

                // save files
                string entriesFile = _tournament.GetFullFileName("entries.json");
                string playersFile = _tournament.GetFullFileName("players.json");

                utils.WriteToJson<Models.Entry>(entries, entriesFile);

                OnProgressUpdated(new ProgressEventArgs($"Saved entires to {entriesFile}", LogLevel.Debug));
                utils.WriteToJson<Player>(players, playersFile);
                OnProgressUpdated(new ProgressEventArgs($"Saved palyers to {playersFile}", LogLevel.Debug));
                
                return (entries, players);
                }
            }
            catch (Exception ex)
            {
                OnProgressUpdated(new ProgressEventArgs($"ERROR: {ex.Message}", LogLevel.Error));
                OnProgressUpdated(new ProgressEventArgs($"Exception Type: {ex.GetType().Name}", LogLevel.Error));
                if (ex.InnerException != null)
                {
                    OnProgressUpdated(new ProgressEventArgs($"Inner Exception: {ex.InnerException.Message}", LogLevel.Error));
                }
                throw; // Re-throw to let the ViewModel handle it
            }
        }

        async Task<Models.Entry?> ParseSummaryPage(IPage page)
        {
            // 1. Extract player name
            var pInfoText = await page.Locator("h3").Filter(new LocatorFilterOptions { HasTextString = "Player Summary -" }).TextContentAsync();
            string playerName = "";
            if (pInfoText != null)
            {
                playerName = pInfoText.CleanName() ?? "";
                OnProgressUpdated(new ProgressEventArgs($"\t{playerName}", LogLevel.Debug));
            }
            var tables = await page.QuerySelectorAllAsync("table");
            foreach (var table in tables)
            {
                var headers = await table.QuerySelectorAllAsync("th");
                var headerTexts = await Task.WhenAll(headers.Select(th => th.InnerTextAsync()));

                if (headerTexts.Contains("Tournament Fees") && headerTexts.Contains("Amount"))
                {


                    DataTable dataTable = new DataTable();
                    dataTable.Columns.Add("Tournament Fees");
                    dataTable.Columns.Add("Amount");

                    var rows = await table.QuerySelectorAllAsync("tr");
                    var result = new List<Dictionary<string, string>>();
                    foreach (var row in rows.Skip(1))
                    {
                        var cells = await row.QuerySelectorAllAsync("td");
                        if (cells.Count == 2)
                        {
                            DataRow dr = dataTable.NewRow();
                            dr[0] = await cells[0].InnerTextAsync();
                            dr[1] = await cells[1].InnerTextAsync();
                            dataTable.Rows.Add(dr);
                        }
                    }

                    Models.Entry ent = dataTable.SummaryTableToEntry(playerName);
                    return ent;
                }
            }

            return null;
        }

        async Task<Player?> ParseProfilePage(IPage page, string? playerDisplayName)
        {
            var profileTblLocator = page.Locator("td.omnipong center form table").First;
            var profileTbl = await profileTblLocator.ElementHandlesAsync();
            if (profileTbl != null)
            {
                var headerNames = await profileTblLocator.Locator("tr th").EvaluateAllAsync<string[]>("ths => ths.map(th => th.textContent.trim())");
                // get table rows
                var rows = await profileTblLocator.Locator("tr").EvaluateAllAsync<string[][]>(
@"trs => trs.map(tr => Array.from(tr.querySelectorAll('td')).map(td => {
    let cellValue = '';
    const select = td.querySelector('select');
    if (select) cellValue = select.value.trim();
    const input = td.querySelector('input');  
    if (input) { 
       if (cellValue) cellValue += ',';
       cellValue += input.value.trim();
    }
    if (!cellValue) {
       cellValue = td.textContent.trim();
    }
    return cellValue;}))"
                    );

                var profilData = new List<ProfileTablData>();
                foreach (var row in rows)
                {
                    if (row.Length == 0) continue;
                    var data = new ProfileTablData();
                    for (int j = 0; j < Math.Min(row.Length, headerNames.Length); j++)
                    {
                        switch (headerNames[j])
                        {
                            case "Information":
                                data.Information = Convert.ToString(row[j]);
                                break;
                            case "Value":
                                data.Value = Convert.ToString(row[j]);
                                break;
                            case "Notes":
                                data.Notes = Convert.ToString(row[j]);
                                break;
                            default:
                                break;
                        }
                    }
                    profilData.Add(data);
                }

                return profilData.ProfileTableDataToPlayer(playerDisplayName);
            }
            return null;
        }

    }
}
