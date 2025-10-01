using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SocialNetwork.Domain.Entities.dbo;
using SocialNetwork.Domain.Result;
using SocialNetwork.Identity.Shared.Context;
using SocialNetwork.Persistance.Base;
using SocialNetwork.Persistance.Context;
using SocialNetwork.Persistance.Interfaces;
using SocialNetwork.Persistance.Models;
using SocialNetwork.Persistance.ModelView;
using SocialNetwork.Persistance.Validate;

namespace SocialNetwork.Persistance.Repositories
{
    public sealed class PublicacionesRepository(SocialNetworkContext socialNetworkContext, IdentityContext identityContext,
        ILogger<PublicacionesRepository> logger, PublicacionesValidate publicacionesValidate) 
        : BaseRepository<Publicaciones>(socialNetworkContext), IPublicacionesRepository
    {
        private readonly SocialNetworkContext socialNetwork_Context = socialNetworkContext;
        private readonly IdentityContext identity_Context = identityContext;
        private readonly ILogger<PublicacionesRepository> logger = logger;
        private readonly PublicacionesValidate publicaciones_Validate = publicacionesValidate;

        public async override Task<OperationResult> Save(Publicaciones entity)
        {
            OperationResult result = new OperationResult();
            try
            {
                publicaciones_Validate.PublicacionesValidations(result, entity);

                result = await base.Save(entity);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = "Error al guardar la publicacion";
                logger.LogError(result.Message, ex.ToString());
            }
            return result;
        }
        public async override Task<OperationResult> Update(Publicaciones entity)
        {
            OperationResult result = new OperationResult();
            try
            {
                publicaciones_Validate.PublicacionesValidations(result, entity);

                Publicaciones? publicacionToUpdate = await socialNetwork_Context.Publicaciones.FindAsync(entity.PublicacionID);

                publicacionToUpdate.PublicacionID = entity.PublicacionID;
                publicacionToUpdate.UsuarioID = entity.UsuarioID;
                publicacionToUpdate.Contenido = entity.Contenido;
                publicacionToUpdate.FechaPublicacion = DateTime.Now;
                publicacionToUpdate.Imagen = entity.Imagen;
                publicacionToUpdate.Video = entity.Video;

                result = await base.Update(publicacionToUpdate);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = "Error al actualizar la publicacion";
                logger.LogError(result.Message, ex.ToString());
            }
            return result;
        }
        public async override Task<OperationResult> Remove(Publicaciones entity)
        {
            OperationResult result = new OperationResult();
            try
            {
                result = await base.Remove(entity);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = "Error al eliminar la publicacion";
                logger.LogError(result.Message, ex.ToString());
            }
            return result;
        }
        public async override Task<OperationResult> GetAll()
        {
            OperationResult result = new OperationResult();
            try
            {
                var publicacion = await socialNetwork_Context.Publicaciones.OrderByDescending(dbo => dbo.PublicacionID).ToListAsync();
                var usuario = await identity_Context.Users.ToListAsync();

                var data = (from publicaciones in publicacion
                                     join user in usuario on publicaciones.UsuarioID.ToString() equals user.Id.ToString()
                                     select new PublicacionesModel
                                     {
                                         PublicacionID = publicaciones.PublicacionID,
                                         UsuarioID = user.Id.ToString(),
                                         Contenido = publicaciones.Contenido,
                                         FechaPublicacion = publicaciones.FechaPublicacion,
                                         Imagen = publicaciones.Imagen,
                                         Video = publicaciones.Video
                                     }).ToList();
                result.Data = data;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = "Error al obtener las publicaciones.";
                logger.LogError(result.Message, ex.ToString());
            }
            return result;
        }
        public async override Task<OperationResult> GetById(int id)
        {
            OperationResult result = new OperationResult();
            try
            {
                var publicacion = await socialNetwork_Context.Publicaciones.OrderByDescending(dbo => dbo.PublicacionID).ToListAsync();
                var usuario = await identity_Context.Users.ToListAsync();

                var datosPublicacion = (from publicaciones in publicacion
                               join user in usuario on publicaciones.UsuarioID.ToString() equals user.Id.ToString()
                               where publicaciones.PublicacionID == id
                               select new PublicacionesModel
                               {
                                   PublicacionID = publicaciones.PublicacionID,
                                   UsuarioID = user.Id.ToString(),
                                   Contenido = publicaciones.Contenido,
                                   FechaPublicacion = publicaciones.FechaPublicacion,
                                   Imagen = publicaciones.Imagen,
                                   Video = publicaciones.Video
                               }).FirstOrDefault();

                result.Data = datosPublicacion;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = "Error al obtener la publicacion.";
                logger.LogError(result.Message, ex.ToString());
            }
            return result;
        }

        public async Task<OperationResult> GetPostByMyFriends(string userId)
        {
            OperationResult result = new OperationResult();

            try
            {
                var amigos = await socialNetwork_Context.Amigos
                    .Where(a => a.UsuarioID1 == userId || a.UsuarioID2 == userId)
                    .Select(a => a.UsuarioID1 == userId ? a.UsuarioID2 : a.UsuarioID1)
                    .ToListAsync();

                var usuarios = await identity_Context.Users.ToListAsync();

                var publicaciones = await socialNetwork_Context.Publicaciones
                    .Where(p => amigos.Contains(p.UsuarioID))
                    .OrderByDescending(p => p.FechaPublicacion)
                    .ToListAsync();

                var publicacionesConUsuarios = publicaciones
                    .Join(usuarios, p => p.UsuarioID, u => u.Id, (p, u) => new PublicacionesModel
                    {
                        PublicacionID = p.PublicacionID,
                        UsuarioID = p.UsuarioID,
                        UserName = u.UserName,
                        Foto = u.Foto,
                        Contenido = p.Contenido,
                        FechaPublicacion = p.FechaPublicacion,
                        Imagen = p.Imagen,
                        Video = p.Video
                    }).ToList();

                result.Data = publicacionesConUsuarios;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = "Ha ocurrido un error obteniendo las publicaciones de tus amigos.";
                logger.LogError(result.Message, ex.ToString());
            }
            return result;
        }
        public async Task<OperationResult> MyPosts(string userId)
        {
            OperationResult result = new OperationResult();

            try
            {
                var getUser = await identity_Context.Users
                    .Where(u => u.Id == userId)
                    .Select(u => u.Id)
                    .FirstOrDefaultAsync();

                var publicaciones = await socialNetwork_Context.Publicaciones
                    .Where(p => p.UsuarioID == getUser)
                    .ToListAsync();

                var datos = (from p in publicaciones
                             join u in identity_Context.Users on p.UsuarioID equals u.Id
                             select new MyPostsModelView
                             {
                                 PublicacionID = p.PublicacionID,
                                 UserName = u.UserName,
                                 FotoUsuario = u.Foto,
                                 Contenido = p.Contenido,
                                 FechaPublicacion = p.FechaPublicacion,
                                 Imagen = p.Imagen,
                                 Video = p.Video
                             })
                             .OrderByDescending(p => p.FechaPublicacion)
                             .ToList();

                result.Data = datos;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = "Ha ocurrido un error obteniendo las publicaciones del usuario.";
                logger.LogError(result.Message, ex.ToString());
            }
            return result;
        }
    }
}
