namespace Jerely_api.Models
{
    public class UtilisateurConfigurationModel
    {
        public Guid Id {  get; set; }
        public String? Id_plateform { get; set; }
        public String? Description { get; set; }
        public bool Is_photo { get; set; }
        public String? Type_user {  get; set; }
    }
}
