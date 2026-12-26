using Jerely_api.Data;
using Jerely_api.Helper;
using Jerely_api.Helper.ModelHelper;
using Jerely_api.Models;
using Jerely_api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Jerely_api.Controllers
{
    public class WebController : Controller
    {
        private readonly DataContext? dataContext;
        private readonly ILogger<WebController> logger;
        private readonly R2StorageService r2StorageService;
        public WebController(DataContext? dataContext, ILogger<WebController> logger,R2StorageService r2StorageService)
        {
            this.dataContext = dataContext;
            this.logger = logger;
            this.r2StorageService = r2StorageService;
        }
        [HttpGet("web/inf/{name}")]
        public async Task<IActionResult> Index(string name)
        {
            if(dataContext?.Plateforme == null || dataContext.PlateformeConfiguration == null || dataContext.ProductConfiguration == null || dataContext.UtilisateurConfiguration == null)
            {
                return Problem(
                        statusCode: StatusCodes.Status500InternalServerError,
                        title: "Erreur serveur",
                        detail: "Le context de données est introuvable"
                );
            }
            var pl_in_bd = await dataContext.Plateforme.FirstOrDefaultAsync(p => p.Name!.Equals(name));
            if(pl_in_bd == null)
            {
                return Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "Plateforme introuvable",
                        detail: "Cette plateforme est introuvable"
                );
            }
            var id_pl = pl_in_bd.Id.ToString().ToUpper();
            var pl_conf = await dataContext.PlateformeConfiguration.FirstOrDefaultAsync(p => p.Id_plateform!.Equals(id_pl));
            if(pl_conf == null)
            {
                return Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "Configuration introuvable.",
                        detail: "Aucune configuration n'est associée à la plateforme."
                );
            }
            var key_logo = pl_conf.Logo;
            var key_icon = pl_conf.Favicon;
            pl_conf.Logo = r2StorageService.GetPublicImageUrl(key_logo!);
            pl_conf.Favicon = r2StorageService.GetPublicImageUrl(key_icon!);

            var user_config_in_bd = await dataContext.UtilisateurConfiguration.FirstOrDefaultAsync(u => u.Id_plateform!.Equals(id_pl));
            if(user_config_in_bd == null)
            {
                return Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "la configuration utilisateur introuvable.",
                        detail: "Aucune configuration utilisateur n'est associée à la plateforme."
                );
            }
            UtilisateurConfigurationHelper user_helper = new()
            {
                Id = user_config_in_bd.Id.ToString().ToUpper(),
                Id_plateform = id_pl,
                Description = ConvertChampHelper.ToList(user_config_in_bd.Description!),
                Is_photo = user_config_in_bd.Is_photo,
                Type_user = user_config_in_bd.Type_user
            };

            var prod_conf_in_bd = await dataContext.ProductConfiguration.FirstOrDefaultAsync(p => p.Id_plateforme!.Equals(id_pl));
            if(prod_conf_in_bd == null)
            {
                return Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "la configuration produit introuvable.",
                        detail: "Aucune configuration produit n'est associée à la plateforme"
                );
            }
            ProductConfigurationHelper prod_helper = new()
            {
                Id = prod_conf_in_bd.Id.ToString().ToUpper(),
                Id_plateforme = id_pl,
                Description = ConvertChampHelper.ToList(prod_conf_in_bd.Description!),
                Is_photo = prod_conf_in_bd.Is_photo,
                Nombre_photo = prod_conf_in_bd.Nombre_photo,
                Mode_paiemnt = prod_conf_in_bd.Mode_paiemnt,
                Add_number_product = prod_conf_in_bd.Add_number_product
            };

            AllDataPlModel allDataPlModel = new()
            {
                Plateforme = pl_in_bd,
                PlateformeConfiguration = pl_conf,
                ProductConfiguration = prod_helper,
                UtilisateurConfiguration = user_helper
            };
            return Ok(allDataPlModel);
        }

        
        private String GetUserId()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (Guid.TryParse(userId, out Guid id))
                return id.ToString().ToUpper();
            return null;
        }
    }
}
