namespace OmnipongUtil.Models
{
    public class Settings
    {
        public string OmnipongUsername { get; set; } = string.Empty;
        public string OmnipongPassword { get; set; } = string.Empty;
        public string ChromePath { get; set; } = string.Empty;
        public string LastTournamentName { get; set; } = string.Empty;
        public LogLevel MinimumLogLevel { get; set; } = LogLevel.Debug; // Default to Debug to show all activity
        public Dictionary<string, string> EventMappings { get; set; } = new Dictionary<string, string>
        {
            { "U1200", "u1200-rr"},
            { "U1400", "u1400-rr"},
            { "U1600", "u1600-rr"},
            { "U1900", "u1900"},
            { "U2100", "u2100-rr"},
            { "Open",  "open-single-rr"},
            { "OSNGL", "open-single-rr"}
        };
    }
}
