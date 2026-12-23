using Jerely_api.Helper.ModelHelper;
using System.Text.Json.Serialization;

namespace Jerely_api.Helper
{
    public class AllDataPlHelper
    {
        [JsonPropertyName("plateforme")]
        public PlateformHelper? Plateforme { get; set; }
        [JsonPropertyName("plateformeConfiguration")]
        public PlateformConfigurationHelper? PlateformeConfiguration { get; set; }
        [JsonPropertyName("utilisateurConfiguration")]
        public UtilisateurConfigurationHelper? UtilisateurConfiguration { get; set; }
        [JsonPropertyName("productConfiguration")]
        public ProductConfigurationHelper? ProductConfiguration {  get; set; }
        
    }
}
