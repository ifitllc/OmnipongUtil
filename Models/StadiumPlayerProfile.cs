using System.Text.Json.Serialization;

namespace OmnipongUtil.Models
{
    public class StadiumPlayerProfile
    {
        [JsonPropertyName("playerId")]
        public int Id { get; set; }
        [JsonPropertyName("memberId")]
        public int? MemberId { get; set; }  // if player doesn't have USATT member id, leave it empty
        [JsonPropertyName("events")]
        public string Events { get; set; } // comma delim

        [JsonPropertyName("lastName")]
        public string LastName { get; set; }

        [JsonPropertyName("firstName")]
        public string FirstName { get; set; }
        [JsonPropertyName("birthDate")]
        public string BirthDate { get; set; } // FORMATED YYYY-MM-DD
        [JsonPropertyName("gender")]
        public string Gender { get; set; } // M or F
        [JsonPropertyName("phone")]
        public string PhoneNumber { get; set; }
        [JsonPropertyName("email")]
        public string Email { get; set; }
        [JsonPropertyName("address")]
        public string Address { get; set; }
        [JsonPropertyName("city")]
        public string City { get; set; }
        [JsonPropertyName("state")]
        public string State { get; set; }
        [JsonPropertyName("zipCode")]
        public string ZipCode { get; set; }
        [JsonPropertyName("rating")]
        public int? Rating { get; set; }
        [JsonPropertyName("archived")]
        public string Archived { get; set; } //true or false
    }
}
