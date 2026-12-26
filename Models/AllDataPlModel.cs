using Jerely_api.Helper;
using Jerely_api.Helper.ModelHelper;
using System.Text.Json.Serialization;

namespace Jerely_api.Models
{
    public class AllDataPlModel
    {
        public PlateformModel? Plateforme { get; set; }
        public PlateformConfigurationModel? PlateformeConfiguration { get; set; }
        public UtilisateurConfigurationHelper? UtilisateurConfiguration { get; set; }
        public ProductConfigurationHelper? ProductConfiguration {  get; set; }
    }
}
