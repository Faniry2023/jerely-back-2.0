using System.Text.Json.Serialization;

namespace Jerely_api.Models
{
    public class PlateformModel
    {
        [JsonPropertyName("id")]
        public Guid Id { get; set; }
        [JsonPropertyName("id_client")]
        public String? Id_client {  get; set; }
        [JsonPropertyName("pl_type")]
        public String? Pl_type {  get; set; }
        [JsonPropertyName("name")]
        public String? Name { get; set; }
        [JsonPropertyName("slug")]
        public String? Slug {  get; set; }
        [JsonPropertyName("description")]
        public String? Description { get; set; }
        [JsonPropertyName("compagny_name")]
        public String? Compagny_name {  get; set; }
        [JsonPropertyName("email")]
        public String? Email { get; set; }
        [JsonPropertyName("statut")]
        public bool Statut {  get; set; }
        [JsonPropertyName("created_at")]
        public DateTime Created_at {  get; set; }
        [JsonPropertyName("update_at")]
        public DateTime Update_at {  get; set; }
        [JsonPropertyName("code")]
        public String? Code { get; set; }
    }
}
