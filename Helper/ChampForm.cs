using System.Text.Json.Serialization;

namespace Jerely_api.Helper
{
    public class ChampForm
    {
        [JsonPropertyName("name")]
        public String? Name {  get; set; }
        [JsonPropertyName("type")]
        public String? Type {  get; set; }
    }
}
