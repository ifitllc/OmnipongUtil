using CsvHelper;
using CsvHelper.Configuration;
using OmnipongUtil.Models;
using System.Globalization;
using Newtonsoft.Json;

namespace OmnipongUtil.Helpers
{
    public class Utils
    {
        public static Dictionary<string, string> EventMappings = new Dictionary<string, string>()
        {
            { "U1200", "u1200-rr"},
            { "U1400", "u1400-rr"},
            { "U1600", "u1600-rr"},
            { "U1900", "u1900"},
            { "U2100", "u2100-rr"},
            { "Open",  "open-single-rr"},
            { "OSNGL", "open-single-rr"}
        };

        public void GenerateStadiumImport(List<Models.Entry> entries, List<Player> players, string csvFile, Action<string>? logCallback = null)
        {
            logCallback?.Invoke($"Starting export: {entries.Count} entries, {players.Count} players");
            
            List<StadiumPlayerProfile> data = new List<StadiumPlayerProfile>();
            foreach (var entry in entries)
            {
                var p = players.Find(el => el.FullName == entry.PlayerName);
                if (p == null)
                {
                    var message = $"Can't find player: {entry.PlayerName}";
                    Console.WriteLine(message);
                    logCallback?.Invoke(message);
                    continue;
                }
                
                if (string.IsNullOrEmpty(entry.Events))
                {
                    var message = $"Player {entry.PlayerName} didn't enroll in any event";
                    Console.WriteLine(message);
                    logCallback?.Invoke(message);
                    continue;
                }
                
                StadiumPlayerProfile sp = new StadiumPlayerProfile();
                sp.Id = p.OmnipongId;
                try
                {
                    sp.Events = GetMappedEvents(entry.Events);
                    logCallback?.Invoke($"Mapped events for {entry.PlayerName}: {entry.Events} -> {sp.Events}");
                }
                catch (Exception ex)
                {
                    var message = $"Failed to map events for {entry.PlayerName}: {ex.Message}";
                    Console.WriteLine(message);
                    logCallback?.Invoke(message);
                    continue;
                }

                if (p.UsattId.HasValue)
                {
                    sp.MemberId = p.UsattId;
                    logCallback?.Invoke($"Using USATT ID {p.UsattId} for {entry.PlayerName}");
                }
                else
                {
                    logCallback?.Invoke($"No USATT ID for {entry.PlayerName}, using profile data");
                    if (!string.IsNullOrEmpty(p.LastName)) sp.LastName = p.LastName;
                    if (!string.IsNullOrEmpty(p.FirstName)) sp.FirstName = p.FirstName;
                    if (!string.IsNullOrEmpty(p.Dob))
                    {
                        if (DateTime.TryParse(p.Dob, out DateTime dt))
                        {

                            sp.BirthDate = dt.ToString("yyyy-MM-DD");
                        }
                        else
                        {
                            var message = $"Missing DOB for {p.FullName}";
                            Console.WriteLine(message);
                            logCallback?.Invoke(message);
                        }
                    }
                    if (!string.IsNullOrEmpty(p.Gender))
                    {
                        sp.Gender = p.Gender;
                    }
                    if (!string.IsNullOrEmpty(p.Phone)) sp.PhoneNumber = p.Phone;
                    if (!string.IsNullOrEmpty(p.Email)) sp.Email = p.Email;
                    if (!string.IsNullOrEmpty(p.Address)) sp.Address = p.Address;
                    if (!string.IsNullOrEmpty(p.City)) sp.City = p.City;
                    if (!string.IsNullOrEmpty(p.State)) sp.State = p.State;
                    if (!string.IsNullOrEmpty(p.PostalCode)) sp.ZipCode = p.PostalCode;
                    if (p.Rating > 0) sp.Rating = p.Rating;
                    sp.Archived = "false";
                }
                data.Add(sp);
            }

            logCallback?.Invoke($"Prepared {data.Count} player profiles for export");

            using (var writer = new StreamWriter(csvFile))
            {
                using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
                {
                    csv.Context.RegisterClassMap<StatdiumMap>();
                    csv.WriteHeader<StadiumPlayerProfile>();
                    csv.NextRecord();
                    foreach (var record in data)
                    {
                        csv.WriteRecord(record);
                        csv.NextRecord();
                    }
                }
            }
            
            logCallback?.Invoke($"CSV file written successfully to {csvFile}");
        }

        static string GetMappedEvents(string srcEvents)
        {
            string[] events = srcEvents.Split(new char[] { ',', ' ', ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            var mapped = events.Select(e => EventMappings[e]).ToList();
            return string.Join(",", mapped);
        }

        static void CreateDirectoryIfNotExist(string fileName)
        {
            FileInfo fi = new FileInfo(fileName);
            var di = fi.Directory;
            if (di != null && !di.Exists)
            {
                di.Create();
            }
        }

        public void WriteToJson<T>(List<T> data, string fileName)
        {
            var jsonText = JsonConvert.SerializeObject(data, Formatting.Indented);
            CreateDirectoryIfNotExist(fileName);
            File.WriteAllText(fileName, jsonText);
        }
    }

    public sealed class StatdiumMap : ClassMap<StadiumPlayerProfile>
    {
        public StatdiumMap()
        {
            Map(m => m.Id).Name("playerId");
            Map(m => m.MemberId).Name("memberId");
            Map(m => m.LastName).Name("lastName");
            Map(m => m.FirstName).Name("firstName");
            Map(m => m.Rating).Name("rating");
            Map(m => m.Gender).Name("gender");
            Map(m => m.BirthDate).Name("birthDate");
            Map(m => m.Address).Name("address");
            Map(m => m.City).Name("city");
            Map(m => m.State).Name("state");
            Map(m => m.ZipCode).Name("zipCode");
            Map(m => m.Events).Name("events");
            Map(m => m.PhoneNumber).Name("phone");
            Map(m => m.Email).Name("email");
        }
    }
}
