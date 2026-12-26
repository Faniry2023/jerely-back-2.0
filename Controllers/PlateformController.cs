using Jerely_api.Data;
using Jerely_api.Helper;
using Jerely_api.Helper.ModelHelper;
using Jerely_api.Models;
using Jerely_api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.Tasks;

namespace Jerely_api.Controllers
{
    public class PlateformController : Controller
    {
        private readonly DataContext dataContext;
        private readonly R2StorageService r2Service;
        private readonly ILogger<PlateformController> logger;

        public PlateformController(DataContext dataContext, R2StorageService r2Service,ILogger<PlateformController> logger)
        {
            this.dataContext = dataContext;
            this.r2Service = r2Service;
            this.logger = logger;
        }

        [HttpPost("api/pl/new")]
        public async Task<IActionResult> NewPlateformIndex([FromForm]IFormCollection form)
        {
            if(form == null)
            {
                return Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Requete invalide",
                    detail: "La requête est invalide ou manquant"
                );
            }
            if (dataContext?.Plateforme is null || dataContext?.PlateformeConfiguration is null
                || dataContext?.UtilisateurConfiguration is null || dataContext?.ProductConfiguration is null)
            {
                return Problem(
                        statusCode: StatusCodes.Status500InternalServerError,
                        title: "Erreur serveur",
                        detail: "Le context de données est introuvable"
                );
            }

            if(!form.TryGetValue("all_data_pl", out var all_data_pl_json) || string.IsNullOrWhiteSpace(all_data_pl_json)){
                return Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Requete invalide",
                    detail: "Les données de la plateforme sont manquantes"
                );
            }
            AllDataPlHelper? allDataPl;
            try
            {
                allDataPl = JsonSerializer.Deserialize<AllDataPlHelper>(all_data_pl_json!);
                if(allDataPl is null)
                {
                    return Problem(
                        statusCode: StatusCodes.Status400BadRequest,
                        title: "Format invalide",
                        detail: "Le format des données json est invalide"
                    );
                }
            }
            catch (JsonException)
            {
                return Problem(
                        statusCode: StatusCodes.Status400BadRequest,
                        title: "Lecture impossible",
                        detail: "Erreur lors de la lecture du Json"
                    );
            }
            var imgLogo = form.Files.GetFile("logo");
            var imgIco = form.Files.GetFile("ico")!;

            if(imgLogo is null || imgLogo.Length == 0)
            {
                return Problem(
                        statusCode: StatusCodes.Status400BadRequest,
                        title: "Fichier introuvable",
                        detail: "Le fichier logo est requis."
                    );
            }
            if(imgIco is null || imgIco.Length == 0)
            {
                return Problem(
                        statusCode: StatusCodes.Status400BadRequest,
                        title: "Fichier introuvable",
                        detail: "Le fichier icone est requis."
                    );
            }
            //plateform
            var pl_helper = allDataPl.Plateforme;
            var is_pl_existe = await dataContext.Plateforme.AnyAsync(p => p.Name!.Equals(pl_helper!.Name));
            if (is_pl_existe)
            {
                return Problem(
                        statusCode: StatusCodes.Status409Conflict,
                        title: "Nom deja existé",
                        detail: "Ce nom existe déjà. Veuillez en choisir d'autre!."
                    );
            }
            PlateformModel newPlateform = new()
            {
                Id_client = GetUserId(),
                Pl_type = pl_helper!.Pl_type,
                Name = pl_helper.Name,
                Slug = pl_helper.Slug,
                Description = pl_helper.Description,
                Compagny_name = pl_helper.Compagny_name,
                Email = pl_helper.Email,
                Statut = true,
                Created_at = DateTime.UtcNow,
                Update_at = DateTime.UtcNow
            };

            await dataContext.Plateforme.AddAsync(newPlateform);

            var id_plateform = newPlateform.Id.ToString().ToUpper();
            //configuration plateforme
            var pl_config_helper = allDataPl.PlateformeConfiguration;
            PlateformConfigurationModel configPlateform = new()
            {
                Id_plateform = id_plateform,
                Logo = await r2Service.UploadImageAsync(imgLogo, "pl_logo"),
                Favicon = await r2Service.UploadImageAsync(imgIco, "pl_ico"),
                Primary_color = pl_config_helper!.Primary_color,
                Secondary_color = pl_config_helper.Secondary_color,
                Background = pl_config_helper.Background,
                Theme = pl_config_helper.Theme,
                Currency = pl_config_helper.Currency,
                Timezone = pl_config_helper.Timezone,
            };
            await dataContext.PlateformeConfiguration.AddAsync(configPlateform);

            //configuration utilisateur
            var user_config = allDataPl.UtilisateurConfiguration;
            UtilisateurConfigurationModel new_user_config = new()
            {
                Id_plateform = id_plateform,
                Description = ConvertChampHelper.ToText(user_config!.Description!),
                Is_photo = user_config.Is_photo,
                Type_user = user_config.Type_user,
            };
            await dataContext.UtilisateurConfiguration.AddAsync(new_user_config);

            //configuration product
            var product_config = allDataPl.ProductConfiguration;
            ProductConfigurationModel conf_ptod = new()
            {
                Id_plateforme = id_plateform,
                Description = ConvertChampHelper.ToText(product_config!.Description!),
                Is_photo = product_config.Is_photo,
                Nombre_photo = product_config.Nombre_photo,
                Mode_paiemnt = product_config.Mode_paiemnt,
                Add_number_product = product_config.Add_number_product
            };
            await dataContext.ProductConfiguration.AddAsync(conf_ptod);

            //remplissage des données
            /* USER */
            user_config.Id = new_user_config.Id.ToString();
            user_config.Id_plateform = id_plateform;

            /*PRODUCT*/
            product_config.Id = conf_ptod.Id.ToString();
            product_config.Id_plateforme = id_plateform;


            await dataContext.SaveChangesAsync();
            AllDataPlModel returnData = new()
            {
                Plateforme = newPlateform,
                PlateformeConfiguration = configPlateform,
                UtilisateurConfiguration = user_config,
                ProductConfiguration = product_config,
            };

            return Ok(returnData);

        }

        [HttpGet("api/pl/get/{id}")]
        public async Task<IActionResult> GetPl(string id)
        {
            if (dataContext?.Plateforme is null || dataContext?.PlateformeConfiguration is null
                || dataContext?.UtilisateurConfiguration is null || dataContext?.ProductConfiguration is null || dataContext.Login is null)
            {
                return Problem(
                        statusCode: StatusCodes.Status500InternalServerError,
                        title: "Erreur serveur",
                        detail: "Le context de données est introuvable"
                );
            }
            var id_connected = GetUserId();
            var pl = await dataContext.Plateforme.FirstOrDefaultAsync(p => 
            p.Id_client!.ToUpper().Equals(id_connected) && 
            p.Id.ToString().ToUpper().Equals(id.ToUpper()));
            if(pl == null)
            {
                return Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "Aucun plateforme associée",
                        detail: "Aucune plateforme ne correspond à votre compte"
                );
            }
            var id_pl = pl.Id.ToString().ToUpper();
            var pl_conf = await dataContext.PlateformeConfiguration.FirstOrDefaultAsync(pc => pc.Id_plateform!.Equals(id_pl));
            if (pl_conf == null)
            {
                return Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "Configuration de plateforme introuvable",
                        detail: "Aucune configuration n'a été définie pour cette plateforme. Veuillez contacter l'administrateur"
                );
            }
            var key_logo = pl_conf.Logo;
            var key_icon = pl_conf.Favicon;
            pl_conf.Logo = r2Service.GetPublicImageUrl(key_logo!);
            pl_conf.Favicon = r2Service.GetPublicImageUrl(key_icon!);

            var uti_conf = await dataContext.UtilisateurConfiguration.FirstOrDefaultAsync(u => u.Id_plateform!.Equals(id_pl));
            if (uti_conf == null)
            {
                return Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "Configuration de l'utilisateur introuvable",
                        detail: "Aucune configuration utilisateur n'a été définie pour cette plateforme. Veuillez contacter l'administrateur"
                );
            }
            var prod_conf = await dataContext.ProductConfiguration.FirstOrDefaultAsync(p => p.Id_plateforme!.Equals(id_pl));
            if (prod_conf == null)
            {
                return Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "Configuration du produit introuvable",
                        detail: "Aucune configuration du produit n'a été définie pour cette plateforme. Veuillez contacter l'administrateur"
                );
            }

            AllDataPlModel allDataPlModel = new()
            {
                Plateforme = pl,
                PlateformeConfiguration = pl_conf
            };
            UtilisateurConfigurationHelper utilisateurConfigurationHelper = new()
            {
                Id = uti_conf.Id.ToString().ToUpper(),
                Id_plateform = id_pl,
                Description = ConvertChampHelper.ToList(uti_conf.Description!),
                Is_photo = uti_conf.Is_photo,
                Type_user = uti_conf.Type_user
            };

            ProductConfigurationHelper productConfigurationHelper = new()
            {
                Id = prod_conf.Id.ToString().ToUpper(),
                Id_plateforme = id_pl,
                Description = ConvertChampHelper.ToList(prod_conf.Description!),
                Is_photo = prod_conf.Is_photo,
                Nombre_photo = prod_conf.Nombre_photo,
                Mode_paiemnt = prod_conf.Mode_paiemnt,
            };

            allDataPlModel.UtilisateurConfiguration = utilisateurConfigurationHelper;
            allDataPlModel.ProductConfiguration = productConfigurationHelper;

            return Ok(allDataPlModel);

        }

        [HttpGet("api/pl/all")]
        public async Task<IActionResult> GetAllPlateForm()
        {
            if (dataContext?.Plateforme is null || dataContext?.PlateformeConfiguration is null
                || dataContext?.UtilisateurConfiguration is null || dataContext?.ProductConfiguration is null || dataContext.Login is null)
            {
                return Problem(
                        statusCode: StatusCodes.Status500InternalServerError,
                        title: "Erreur serveur",
                        detail: "Le context de données est introuvable"
                );
            }
            var id_connected = GetUserId();
            var list_plateforme = await dataContext.Plateforme.Where(p =>
            p.Id_client!.ToUpper().Equals(id_connected)).ToListAsync();
            return Ok(list_plateforme);
        }

        [HttpGet("api/pl/getdata/{id_pl}")]
        public async Task<IActionResult> GetAllDataForPl(string id_pl)
        {
            if (dataContext?.Plateforme is null || dataContext?.PlateformeConfiguration is null
                || dataContext?.UtilisateurConfiguration is null || dataContext?.ProductConfiguration is null || dataContext.Login is null)
            {
                return Problem(
                        statusCode: StatusCodes.Status500InternalServerError,
                        title: "Erreur serveur",
                        detail: "Le context de données est introuvable"
                );
            }
            var pl = await dataContext.Plateforme.FirstOrDefaultAsync(p => p.Id.ToString().ToUpper().Equals(id_pl.ToUpper()));
            if (pl is null)
            {
                return Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "Plateforme introuvable",
                        detail: "Cette plateforme est introuvable"
                );
            }
            var pl_conf = await dataContext.PlateformeConfiguration.FirstOrDefaultAsync(pc => pc.Id_plateform!.Equals(id_pl));
            if (pl_conf == null)
            {
                return Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "Configuration introuvable.",
                        detail: "Aucune configuration n'est associée à la plateforme."
                );
            }
            var key_logo = pl_conf.Logo;
            var key_icon = pl_conf.Favicon;
            pl_conf.Logo = r2Service.GetPublicImageUrl(key_logo!);
            pl_conf.Favicon = r2Service.GetPublicImageUrl(key_icon!);

            var conf_prod_model = await dataContext.ProductConfiguration.FirstOrDefaultAsync(cp => cp.Id_plateforme!.Equals(id_pl));
            if (conf_prod_model == null)
            {
                return Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "la configuration produit introuvable.",
                        detail: "Aucune configuration produit n'est associée à la plateforme"
                );
            }
            ProductConfigurationHelper conf_prod_helper = new()
            {
                Id = conf_prod_model.Id.ToString().ToUpper(),
                Id_plateforme = id_pl,
                Description = ConvertChampHelper.ToList(conf_prod_model.Description!),
                Is_photo = conf_prod_model.Is_photo,
                Nombre_photo = conf_prod_model.Nombre_photo,
                Mode_paiemnt = conf_prod_model.Mode_paiemnt,
                Add_number_product = conf_prod_model.Add_number_product,
            };

            var conf_user_model = await dataContext.UtilisateurConfiguration.FirstOrDefaultAsync(cu => cu.Id_plateform!.Equals(id_pl));
            if (conf_user_model == null)
            {
                return Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "la configuration utilisateur introuvable.",
                        detail: "Aucune configuration utilisateur n'est associée à la plateforme."
                );
            }
            UtilisateurConfigurationHelper conf_user_helper = new()
            {
                Id = conf_user_model.Id.ToString().ToUpper(),
                Id_plateform = id_pl,
                Description = ConvertChampHelper.ToList(conf_user_model?.Description!),
                Is_photo = conf_user_model!.Is_photo,
                Type_user = conf_user_model.Type_user,
            };

            AllDataPlModel all_data = new()
            {
                Plateforme = pl,
                PlateformeConfiguration = pl_conf,
                UtilisateurConfiguration = conf_user_helper,
                ProductConfiguration = conf_prod_helper
            };
            return Ok(all_data);
        }

        [HttpPut("api/pl/update")]
        public async Task<IActionResult> UpdatePlateformIndex([FromForm] IFormCollection form)
        {
            if (form == null)
            {
                return Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Requete invalide",
                    detail: "La requête est invalide ou manquant"
                );
            }
            if (dataContext?.Plateforme is null || dataContext?.PlateformeConfiguration is null
                || dataContext?.UtilisateurConfiguration is null || dataContext?.ProductConfiguration is null
                || dataContext.Login is null)
            {
                return Problem(
                        statusCode: StatusCodes.Status500InternalServerError,
                        title: "Erreur serveur",
                        detail: "Le context de données est introuvable"
                );
            }

            if (!form.TryGetValue("all_data_pl", out var all_data_pl_json) || string.IsNullOrWhiteSpace(all_data_pl_json))
            {
                return Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Requete invalide",
                    detail: "Les données de la plateforme sont manquantes"
                );
            }
            AllDataPlHelper? allDataPl;
            try
            {
                allDataPl = JsonSerializer.Deserialize<AllDataPlHelper>(all_data_pl_json!);
                if (allDataPl is null)
                {
                    return Problem(
                        statusCode: StatusCodes.Status400BadRequest,
                        title: "Format invalide",
                        detail: "Le format des données json est invalide"
                    );
                }
            }
            catch (JsonException)
            {
                return Problem(
                        statusCode: StatusCodes.Status400BadRequest,
                        title: "Lecture impossible",
                        detail: "Erreur lors de la lecture du Json"
                    );
            }
            var imgLogo = form.Files.GetFile("logo");
            bool isUpdateLogo = true;
            var imgIco = form.Files.GetFile("ico")!;
            bool isUpdateIcon = true;

            if (imgLogo is null || imgLogo.Length == 0)
            {
                isUpdateLogo = false;
            }
            if (imgIco is null || imgIco.Length == 0)
            {
                isUpdateIcon = false;
            }
            //plateform
            var pl_helper = allDataPl.Plateforme;
            var id_pl = pl_helper!.Id!.ToUpper();
            var pl_in_bd = await dataContext.Plateforme.FirstOrDefaultAsync(p => p.Id.ToString().ToUpper().Equals(id_pl));
            if(pl_in_bd is null)
            {
                return Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "plateforme introuvable",
                        detail: "Cette plateforme est introuvable"
                );
            }
            pl_in_bd.Pl_type = pl_helper.Pl_type;
            pl_in_bd.Name = pl_helper.Name;
            pl_in_bd.Slug = pl_helper.Slug;
            pl_in_bd.Description = pl_helper.Description;
            pl_in_bd.Compagny_name = pl_helper.Compagny_name;
            pl_in_bd.Email = pl_helper.Email;
            pl_in_bd.Statut = pl_helper.Statut;
            pl_in_bd.Update_at = DateTime.UtcNow;
            //Aucune configuration n'est associée à la plateforme

            //configuration plateforme
            var pl_config_in_bd = await dataContext.PlateformeConfiguration.FirstOrDefaultAsync(pc => pc.Id_plateform!.Equals(id_pl));
            if(pl_config_in_bd == null)
            {
                return Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "Configuration introuvable.",
                        detail: "Aucune configuration n'est associée à la plateforme."
                );
            }
            var pl_config_helerp = allDataPl.PlateformeConfiguration;
            pl_config_in_bd.Primary_color = pl_config_helerp!.Primary_color;
            pl_config_in_bd.Secondary_color = pl_config_helerp.Secondary_color;
            pl_config_in_bd.Background = pl_config_helerp.Background;
            pl_config_in_bd.Theme = pl_config_helerp.Theme;
            pl_config_in_bd.Currency = pl_config_helerp.Currency;
            pl_config_in_bd.Timezone = pl_config_helerp.Timezone;
            var old_key_logo = pl_config_in_bd.Logo;
            var old_key_ico = pl_config_in_bd.Favicon;
            var new_key_logo = string.Empty;
            var new_key_ico = string.Empty;
            if (isUpdateLogo)
            {
                
                new_key_logo = await r2Service.UploadImageAsync(imgLogo!, "pl_logo");
                if (string.IsNullOrEmpty(new_key_logo))
                {
                    return Problem(
                        statusCode: StatusCodes.Status502BadGateway,
                        title: "Mise à jour du logo impossible",
                        detail: "Le nouveau logo n'a pas pu être envoyé. Aucune modification n'a été appliquée, veuillez réessayer."
                    );
                }
                pl_config_in_bd.Logo = new_key_logo;
                if(!await r2Service.DeleteImageAsync(old_key_logo!))
                    logger.LogWarning("Ancien logo non supprimé du stockage : {Logo}", old_key_logo);
            }
            if (isUpdateIcon)
            {
                
                new_key_ico = await r2Service.UploadImageAsync(imgIco!, "pl_ico");
                if (string.IsNullOrEmpty(new_key_ico))
                {
                    return Problem(
                        statusCode: StatusCodes.Status502BadGateway,
                        title: "Mise à jour d'icone impossible",
                        detail: "Le nouveau icon n'a pas pu être envoyé. Aucune modification n'a été appliquée, veuillez réessayer."
                    );
                }
                pl_config_in_bd.Favicon = new_key_ico;
                if (!await r2Service.DeleteImageAsync(old_key_ico!))
                    logger.LogWarning("Ancien icon non supprimé du stockage : {Logo}", old_key_ico);
            }

                var prod_conf_in_bd = await dataContext.ProductConfiguration.FirstOrDefaultAsync(pc => pc.Id_plateforme!.Equals(id_pl));
            if (prod_conf_in_bd == null)
            {
                return Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "Configuration du produit introuvable.",
                        detail: "Aucune configuration du produit n'est associée à la plateforme."
                );
            }
            var pr_cf_hp = allDataPl.ProductConfiguration;
            prod_conf_in_bd.Description = ConvertChampHelper.ToText(pr_cf_hp!.Description!);
            prod_conf_in_bd.Is_photo = pr_cf_hp.Is_photo;
            prod_conf_in_bd.Nombre_photo = pr_cf_hp.Nombre_photo;
            prod_conf_in_bd.Mode_paiemnt = pr_cf_hp.Mode_paiemnt;
            prod_conf_in_bd.Add_number_product = pr_cf_hp.Add_number_product;

            var user_conf_in_bd = await dataContext.UtilisateurConfiguration.FirstOrDefaultAsync(uc => uc.Id_plateform!.Equals(id_pl));
            if (user_conf_in_bd == null)
            {
                return Problem(
                        statusCode: StatusCodes.Status404NotFound,
                        title: "Configuration utilisateur introuvable.",
                        detail: "Aucune configuration de l'utilisateur n'est associée à la plateforme."
                );
            }
            var user_cf_helper = allDataPl.UtilisateurConfiguration;
            user_conf_in_bd.Description = ConvertChampHelper.ToText(user_cf_helper!.Description!);
            user_conf_in_bd.Is_photo = user_cf_helper.Is_photo;
            user_conf_in_bd.Type_user = user_cf_helper.Type_user;


            await dataContext.SaveChangesAsync();
            pl_config_in_bd.Logo = r2Service.GetPublicImageUrl(isUpdateLogo ? new_key_logo : old_key_logo!);
            pl_config_in_bd.Favicon = r2Service.GetPublicImageUrl(isUpdateIcon ? new_key_ico : old_key_ico!);

            AllDataPlModel returnData = new()
            {
                Plateforme = pl_in_bd,
                PlateformeConfiguration = pl_config_in_bd,
                UtilisateurConfiguration = user_cf_helper,
                ProductConfiguration = pr_cf_hp,
            };

            return Ok(returnData);

        }
        [HttpGet("api/verify/pl")]
        public async Task<IActionResult> VerifPl()
        {
            if (dataContext?.Plateforme is null || dataContext?.PlateformeConfiguration is null
                || dataContext?.UtilisateurConfiguration is null || dataContext?.ProductConfiguration is null
                || dataContext.Login is null)
            {
                return Problem(
                        statusCode: StatusCodes.Status500InternalServerError,
                        title: "Erreur serveur",
                        detail: "Le context de données est introuvable"
                );
            }
            var is_have_pl = await dataContext.Plateforme.AnyAsync(pl => pl.Id_client!.Equals(GetUserId()));
            return Ok(is_have_pl);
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
