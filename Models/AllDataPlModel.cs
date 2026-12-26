using Jerely_api.Helper;
using Jerely_api.Helper.ModelHelper;
using System.Text.Json.Serialization;

namespace Jerely_api.Models
{
    public class AllDataPlModel
    {
        [JsonPropertyName("plateforme")]
        public PlateformModel? Plateforme { get; set; }
        [JsonPropertyName("plateformeConfiguration")]
        public PlateformConfigurationModel? PlateformeConfiguration { get; set; }
        [JsonPropertyName("utilisateurConfiguration")]
        public UtilisateurConfigurationHelper? UtilisateurConfiguration { get; set; }
        [JsonPropertyName("productConfiguration")]
        public ProductConfigurationHelper? ProductConfiguration {  get; set; }
    }
}
