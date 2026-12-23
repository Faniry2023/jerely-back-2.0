using Jerely_api.Models;
using Microsoft.EntityFrameworkCore;

namespace Jerely_api.Data
{
    public class DataContext(DbContextOptions<DataContext> options) : DbContext(options)
    {
        public DbSet<LoginModel> Login { get; set; }
        public DbSet<CodeVerificationModel> CodeVerification { get; set; }
        public DbSet<UtilisateurConfigurationModel> UtilisateurConfiguration { get; set; }
        public DbSet<ProductConfigurationModel> ProductConfiguration { get; set; }
        public DbSet<PlateformModel> Plateforme { get; set; }
        public DbSet<PlateformConfigurationModel> PlateformeConfiguration { get; set; }
    }
}
