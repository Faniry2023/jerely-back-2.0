using System.Text.Json.Serialization;

namespace Jerely_api.Helper.ModelHelper
{
    public class ProductConfigurationHelper
    {
        [JsonPropertyName("id")]
        public String? Id { get; set; }
        [JsonPropertyName("id_plateforme")]
        public String? Id_plateforme { get; set; }
        [JsonPropertyName("description")]
        public List<ChampForm>? Description { get; set; } = new();
        [JsonPropertyName("is_photo")]
        public bool Is_photo { get; set; }
        [JsonPropertyName("nombre_photo")]
        public int Nombre_photo { get; set; }
        [JsonPropertyName("mode_paiemnt")]
        public String? Mode_paiemnt { get; set; }
        [JsonPropertyName("add_number_product")]
        public bool Add_number_product {  get; set; }
    }
}
