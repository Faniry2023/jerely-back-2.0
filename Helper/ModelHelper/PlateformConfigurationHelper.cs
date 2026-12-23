using System.Text.Json.Serialization;

namespace Jerely_api.Helper.ModelHelper
{
    public class PlateformConfigurationHelper
    {
        [JsonPropertyName("id")]
        public String? Id { get; set; }
        [JsonPropertyName("id_plateform")]
        public String? Id_plateform { get; set; }
        [JsonPropertyName("logo")]
        public String? Logo { get; set; }
        [JsonPropertyName("favicon")]
        public String? Favicon { get; set; }
        [JsonPropertyName("primary_color")]
        public String? Primary_color { get; set; }
        [JsonPropertyName("secondary_color")]
        public String? Secondary_color { get; set; }
        [JsonPropertyName("background")]
        public String? Background { get; set; }
        [JsonPropertyName("theme")]
        public bool Theme { get; set; }
        [JsonPropertyName("currency")]
        public String? Currency { get; set; }
        [JsonPropertyName("timezone")]
        public String? Timezone { get; set; }
    }
}
