using Microsoft.Maui.LifecycleEvents;
using OmnipongUtil.Models;
using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;

namespace OmnipongUtil.Helpers
{
    public static class Extensions
    {
        public static string GetFullFileName(this string tournament, string fileName)
        {
            var appDataPath = FileSystem.AppDataDirectory;
            var tournamentFolder = Path.Combine(appDataPath, tournament);
            
            if (!Directory.Exists(tournamentFolder))
            {
                Directory.CreateDirectory(tournamentFolder);
            }
            
            return Path.Combine(tournamentFolder, fileName);
        }

        public static string? CleanName(this string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return null;

            // Remove "Player Summary -" prefix
            var cleaned = text.Replace("Player Summary -", "").Trim();
            
            // Remove extra whitespace
            cleaned = Regex.Replace(cleaned, @"\s+", " ");
            
            return cleaned;
        }

        public static decimal? ToDecimal(this string text)
        {
            if (decimal.TryParse(text, System.Globalization.NumberStyles.Currency | System.Globalization.NumberStyles.AllowParentheses, new CultureInfo("en-US"),  out decimal result))
            {
                return result;
            }
            return null;
        }

        public static Models.Entry SummaryTableToEntry(this DataTable table, string playerName)
        {
            var entry = new Models.Entry { PlayerName = playerName };

            foreach (DataRow row in table.Rows)
            {
                var feeType = row[0]?.ToString()?.Trim() ?? "";
                var amountStr = row[1]?.ToString()?.Trim() ?? "0";

                decimal? amount = amountStr.ToDecimal();

                var rowIdentifier = "";

                if (feeType.StartsWith("Events:"))
                {
                    rowIdentifier = "event";
                } else if (feeType.StartsWith("USATT membership"))
                {
                    rowIdentifier = "membership";
                } else if (feeType.StartsWith("Late Entry fee"))
                {
                    rowIdentifier = "late fee";
                } else if (feeType.StartsWith("Fee adjustment"))
                {
                    rowIdentifier = "adjustment";
                } else if (feeType.StartsWith("Donation"))
                {
                    rowIdentifier = "donation";
                } else if (feeType.StartsWith("Total Fees"))
                {
                    rowIdentifier = "fee";
                } else if (feeType.StartsWith("An online"))
                {
                    rowIdentifier = "payment";
                } else if (feeType.StartsWith("Balance"))
                {
                    rowIdentifier = "balance";
                }

                if (amount.HasValue)
                {
                    switch (rowIdentifier)
                    {
                        case "events":
                        case "event":
                            entry.Events = feeType.Replace("Events:", "").Trim();
                            entry.EventFee = amount.Value;
                            break;
                        case "membership":
                            entry.Membership = amount.Value;
                            break;
                        case "late fee":
                            entry.LateFee = amount.Value;
                            break;
                        case "adjustment":
                            entry.Adjustment = amount.Value;
                            break;
                        case "donation":
                            entry.Donation = amount.Value;
                            break;
                        case "fee":
                            entry.Fee = amount.Value;
                            break;
                        case "payment":
                            entry.Payment = amount.Value;
                            break;
                        case "balance":
                            entry.Balance = amount.Value;
                            break;
                    }
                }
                else
                {
                    // If not a decimal, might be the events string
                    if (feeType.ToLower().Contains("event") && !string.IsNullOrWhiteSpace(amountStr))
                    {
                        entry.Events = amountStr;
                    }
                }
            }

            return entry;
        }

        public static Player? ProfileTableDataToPlayer(this List<ProfileTablData> profileData, string? playerDisplayName)
        {
            if (profileData == null || !profileData.Any())
                return null;

            var player = new Player { FullName = playerDisplayName ?? "" };

            foreach (var data in profileData)
            {
                var info = data.Information?.ToLower().Trim() ?? "";
                var value = data.Value?.Trim() ?? "";

                switch (info)
                {
                    case "omnipong id":
                    case "id":
                        if (int.TryParse(value, out int omnipongId))
                            player.OmnipongId = omnipongId;
                        break;
                    case "usatt #":
                    case "usatt":
                        if (int.TryParse(value, out int usattId))
                            player.UsattId = usattId;
                        break;
                    case "rating":
                        if (int.TryParse(value, out int rating))
                            player.Rating = rating;
                        break;
                    case "last name":
                        player.LastName = value;
                        break;
                    case "first name":
                        player.FirstName = value;
                        break;
                    case "address":
                        player.Address = value;
                        break;
                    case "city":
                        player.City = value;
                        break;
                    case "state":
                        player.State = value;
                        break;
                    case "zip":
                    case "postal code":
                        player.PostalCode = value;
                        break;
                    case "email":
                        player.Email = value;
                        break;
                    case "phone":
                    case "phone number":
                        player.Phone = value;
                        break;
                    case "club":
                        player.Club = value;
                        break;
                    case "dob":
                    case "date of birth":
                        player.Dob = value;
                        break;
                    case "gender":
                        player.Gender = value;
                        break;
                }
            }

            return player;
        }
    }
}
