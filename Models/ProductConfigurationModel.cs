using Jerely_api.Helper;
using System.Text.Json.Serialization;

namespace Jerely_api.Models
{
    public class ProductConfigurationModel
    {
        public Guid Id { get; set; }
        public String? Id_plateforme { get; set; }
        public String? Description { get; set; }
        public bool Is_photo {  get; set; }
        public int Nombre_photo {  get; set; }
        public String? Mode_paiemnt {  get; set; }
        public bool Add_number_product { get; set; }
    }
}
