using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SocialNetwork.Application.Contracts.Entities;
using SocialNetwork.Application.Dtos.Entities;
using SocialNetwork.Application.Model.ViewModel;
using SocialNetwork.Persistance.Models;
using SocialNetwork.Persistance.Models.ViewModel;
using SocialNetwork.Persistance.ModelView;
using SocialNetwork.Web.Helpers.Perfil;
using SocialNetwork.Web.Middlewares;

namespace SocialNetwork.Web_.Controllers
{
    [ServiceFilter(typeof(LoginAuthorize))]
    [Authorize(Roles = "Basic")]
    public class PublicacionesController : Controller
    {
        private readonly IPublicacionesService publicaciones_Service;
        private readonly IComentariosService comentarios_Service;
        private readonly PerfilHelper perfil_Helper;

        public PublicacionesController(IPublicacionesService publicacionesService, IComentariosService comentariosService, PerfilHelper perfilHelper)
        {
            publicaciones_Service = publicacionesService;
            comentarios_Service = comentariosService;
            perfil_Helper = perfilHelper;
        }

        public async Task<IActionResult> Index()
        {
            PostCommentViewModel viewModel = new PostCommentViewModel();

            var publicacionResult = await publicaciones_Service.MyPosts();
            if (publicacionResult.IsSuccess)
            {
                viewModel.MyPost = (List<MyPostsModelView>) publicacionResult.Model;
            }
            else
            {
                viewModel.MyPost = new List<MyPostsModelView>();
            }

            var comentariosResult = await comentarios_Service.GetAllAsync();
            if (comentariosResult.IsSuccess)
            {
                viewModel.Comentarios = (List<ComentariosModels>)comentariosResult.Model;
            }
            else
            {
                viewModel.Comentarios = new List<ComentariosModels>();
            }

                return View(viewModel);
        }

        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PublicacionesDto dto, IFormFile file)
        {
            try
            {
                var result = await publicaciones_Service.SaveAsync(dto);

                if (result.IsSuccess)
                {
                    dto = result.Model;
                    dto = await perfil_Helper.UpdatePostPhoto(dto, file);
                }
                if (dto.Imagen != null && dto.PublicacionID > 0)
                {
                    await publicaciones_Service.UpdateAsync(dto);
                }

                if (!result.IsSuccess)
                {
                    result.IsSuccess = false;
                    ViewBag.Message = result.Messages;

                    return View(dto);
                }
                else
                {
                    return RedirectToAction("Index", "Publicaciones");
                }
            }
            catch
            {
                return View();
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            var result = await publicaciones_Service.GetByIDAsync(id);
            if (result.IsSuccess)
            {
                PublicacionesViewModel model = (PublicacionesViewModel)result.Model;
                return View(model);
            }
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(PublicacionesDto dto, IFormFile file)
        {
            var result = await publicaciones_Service.UpdateAsync(dto);
            if (result.IsSuccess)
            {
                dto = result.Model;
                dto = await perfil_Helper.UpdatePostPhoto(dto, file);
                var resultToUpdate = await publicaciones_Service.UpdateAsync(dto);

                if (!resultToUpdate.IsSuccess)
                {
                    result.IsSuccess = false;
                    ViewBag.Message = result.Messages;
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
                return RedirectToAction("Index", "Publicaciones");
            }
        }

        public async Task<IActionResult> Delete(int id)
        {
            var result = await publicaciones_Service.GetByIDAsync(id);
            if (result.IsSuccess)
            {
                PublicacionesViewModel model = (PublicacionesViewModel)result.Model;
                return View(model);
            }
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(PublicacionesDto dto)
        {
            try
            {
                var result = await publicaciones_Service.RemoveAsync(dto);

                if (result.IsSuccess)
                {
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    ViewBag.Message = result.Messages;
                    return RedirectToAction(nameof(Index));
                }
            }
            catch
            {
                return View();
            }
        }
    }
}
