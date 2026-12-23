using System.Text.Json.Serialization;

namespace Jerely_api.Helper.ModelHelper
{
    public class UtilisateurConfigurationHelper
    {
        [JsonPropertyName("id")]
        public String? Id { get; set; }
        [JsonPropertyName("id_plateform")]
        public String? Id_plateform { get; set; }
        [JsonPropertyName("description")]
        public List<ChampForm>? Description { get; set; } = new();
        [JsonPropertyName("is_photo")]
        public bool Is_photo { get; set; }
        [JsonPropertyName("type_user")]
        public String? Type_user { get; set; }
    }
}
