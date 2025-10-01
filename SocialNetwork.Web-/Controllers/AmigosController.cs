using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SocialNetwork.Application.Contracts.Entities;
using SocialNetwork.Application.Dtos.Entities;
using SocialNetwork.Application.Services;
using SocialNetwork.Persistance.Models;
using SocialNetwork.Persistance.ModelView;
using SocialNetwork.Web.Middlewares;

namespace SocialNetwork.Web_.Controllers
{
    [ServiceFilter(typeof(LoginAuthorize))]
    [Authorize(Roles = "Basic")]
    public class AmigosController : Controller
    {
        private readonly IAmigosService amigos_Service;
        private readonly IPublicacionesService publicaciones_Service;
        private readonly IComentariosService comentarios_Service;

        public AmigosController(IAmigosService amigosService, IPublicacionesService publicacionesService, IComentariosService comentariosService)
        {
            amigos_Service = amigosService;
            publicaciones_Service = publicacionesService;
            comentarios_Service = comentariosService;
        }

        [HttpGet]
        public async Task<IActionResult> FindFriends()
        {
            AmigosModelView amigos = new AmigosModelView();

            var publicacionResult = await publicaciones_Service.GetPostByMyFriends();
            if (publicacionResult.IsSuccess)
            {
                amigos.Publicaciones = (List<PublicacionesModel>)publicacionResult.Model;
            }
            
            var amigosResult = await amigos_Service.GetFriendsAsync();
            if (amigosResult.IsSuccess)
            {
                amigos.Friends = (List<MyFriendsModelView>)amigosResult.Model;
            }

            var comentariosResult = await comentarios_Service.GetAllAsync();
            if (comentariosResult.IsSuccess)
            {
                amigos.Comments = (List<ComentariosModels>)comentariosResult.Model;
            }

            return View(amigos);

        }

        [HttpPost]
        public async Task<IActionResult> FindFriends(string friendUserName)
        {
            AmigosModelView amigos = new AmigosModelView();

            if(HttpContext.Request.Method == "POST" && string.IsNullOrEmpty(friendUserName))
            {
                ViewBag.Message = "Este campo es requerido, no se puede dejar en blanco";

                var publicacionResult = await publicaciones_Service.GetPostByMyFriends();
                if (publicacionResult.IsSuccess)
                {
                    amigos.Publicaciones = (List<PublicacionesModel>)publicacionResult.Model;
                }

                var amigosResult = await amigos_Service.GetFriendsAsync();
                if (amigosResult.IsSuccess)
                {
                    amigos.Friends = (List<MyFriendsModelView>)amigosResult.Model;
                }

                var comentariosResult = await comentarios_Service.GetAllAsync();
                if (comentariosResult.IsSuccess)
                {
                    amigos.Comments = (List<ComentariosModels>)comentariosResult.Model;
                }

                return View(amigos);
            }

            if (!string.IsNullOrEmpty(friendUserName))
            {
                var result = await amigos_Service.FindFriendsAsync(friendUserName);
                if (result.IsSuccess)
                {
                    amigos.BuscadorFriends = (List<FindFriendsModelView>)result.Model;
                }
                var publicacionResult = await publicaciones_Service.GetPostByMyFriends();
                if (publicacionResult.IsSuccess)
                {
                    amigos.Publicaciones = (List<PublicacionesModel>)publicacionResult.Model;
                }

                var amigosResult = await amigos_Service.GetFriendsAsync();
                if (amigosResult.IsSuccess)
                {
                    amigos.Friends = (List<MyFriendsModelView>)amigosResult.Model;
                }

                var comentariosResult = await comentarios_Service.GetAllAsync();
                if (comentariosResult.IsSuccess)
                {
                    amigos.Comments = (List<ComentariosModels>)comentariosResult.Model;
                }

            }
                return View(amigos);
        }

        [HttpPost]
        public async Task<IActionResult> AddFriends(AmigosDto dto)
        {
            var friendshipExists = await amigos_Service.FriendshipExistAsync(dto.UsuarioID2);
            if (friendshipExists)
            {
                TempData["ErrorMessage"] = "El usuario indicado ya esta agregado a amigos";
                return RedirectToAction("FindFriends");
            }
            
            var result = await amigos_Service.SaveAsync(dto);
            if (result.IsSuccess)
            {
                TempData["SuccessMessage"] = "Amigo agregado con éxito.";
            }
            else
            {
                TempData["ErrorMessage"] = "Error al agregar al amigo.";
            }
            return RedirectToAction("FindFriends");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(AmigosDto dto)
        {
            try
            {
                var result = await amigos_Service.RemoveAsync(dto);

                if (result.IsSuccess)
                {
                    ViewBag.Messege = "Usuario eliminado con éxito.";
                }
                else
                {
                    ViewBag.Message = "Error eliminando el usuario.";
                }
                return RedirectToAction("FindFriends");
            }
            catch
            {
                return View();
            }
        }
    }
}
