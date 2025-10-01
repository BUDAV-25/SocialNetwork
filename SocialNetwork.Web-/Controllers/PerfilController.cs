using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using SocialNetwork.Application.Contracts.identity;
using SocialNetwork.Application.Dtos.identity.account;
using SocialNetwork.Web.Helpers.Perfil;

namespace SocialNetwork.Web_.Controllers
{
    public class PerfilController : Controller
    {
        private readonly IProfileService profile_Service;
        private readonly PerfilHelper perfil_Helper;

        public PerfilController(IProfileService profileService, PerfilHelper perfilHelper)
        {
            profile_Service = profileService;
            perfil_Helper = perfilHelper;
        }

        public async Task<IActionResult> GoToProfile()
        {
            var user = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await profile_Service.GetUserByEmail(user);

            if(result == null)
            {
                return NotFound("Error 404. Usuario no encontrado");
            }
            return View(result);
        }
        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            var user = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await profile_Service.GetUserByEmail(user);

            if (result == null)
            {
                return NotFound("Error 404. Usuario no encontrado");
            }
            return View(result);
        }
        [HttpPost]
        public async Task<IActionResult> EditProfile(PerfilDto dto, IFormFile file)
        {
            var result = await profile_Service.UpdateProfile(dto);

            if (result.IsSuccess)
            {
                dto = result.Model;
                dto = await perfil_Helper.UpdatePerfilPhoto(dto, file);
                var updateResult = await profile_Service.UpdateProfile(dto);

                if (!updateResult.IsSuccess)
                {
                    result.IsSuccess = false;
                    ViewBag.Message = updateResult.Messages;
                    return View(dto);
                }
            }

            if (!result.IsSuccess)
            {
                result.IsSuccess = false;
                ViewBag.Message = result.Messages;
                return View(dto);
            }
            else
            {
                return RedirectToAction("GoToProfile", "Perfil");
            }
        }
    }
}
