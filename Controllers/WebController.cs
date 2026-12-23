using Jerely_api.Data;
using Jerely_api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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
            var pl = await dataContext.Plateforme.FirstOrDefaultAsync(p => p.Name!.Equals(name));
            if(pl == null)
            {
                return Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "Plateforme introuvable",
                        detail: "Cette plateforme est introuvable"
                );
            }
            var pl_conf = await dataContext.PlateformeConfiguration.FirstOrDefaultAsync(p => p.Id_plateform!.Equals(pl.Id.ToString().ToUpper()));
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
            return View();
        }
    }
}
