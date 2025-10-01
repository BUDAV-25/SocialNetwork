using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SocialNetwork.Domain.Entities.dbo;
using SocialNetwork.Domain.Result;
using SocialNetwork.Identity.Shared.Context;
using SocialNetwork.Persistance.Base;
using SocialNetwork.Persistance.Context;
using SocialNetwork.Persistance.Interfaces;
using SocialNetwork.Persistance.Models;
using SocialNetwork.Persistance.Validate;

namespace SocialNetwork.Persistance.Repositories
{
    public class ComentariosRepository(SocialNetworkContext socialNetworkContext, IdentityContext identityContext, ILogger<ComentariosRepository> logger,
        ComentariosValidate comentariosValidate) : BaseRepository<Comentarios>(socialNetworkContext), IComentariosRepository
    {
        private readonly SocialNetworkContext socialNetwork_Context = socialNetworkContext;
        private readonly IdentityContext identity_Context = identityContext;
        private readonly ComentariosValidate comentarios_Validate = comentariosValidate;
        private readonly ILogger<ComentariosRepository> logger = logger;

        public async override Task<OperationResult> Save(Comentarios entity)
        {
            OperationResult result = new OperationResult();
            try
            {
                comentarios_Validate.ComentariosValidations(result, entity);

                result = await base.Save(entity);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = "Error al realizar el comentario";
                logger.LogError(result.Message, ex.ToString());
            }
            return result;
        }
        public async override Task<OperationResult> Update(Comentarios entity)
        {
            OperationResult result = new OperationResult();
            try
            {
                comentarios_Validate.ComentariosValidations(result, entity);

                Comentarios? comentarioToUpdate = await socialNetwork_Context.Comentarios.FindAsync(entity.ComentarioID);
                
                comentarioToUpdate.ComentarioID = entity.ComentarioID;
                comentarioToUpdate.PublicacionID = entity.PublicacionID;
                comentarioToUpdate.UsuarioID = entity.UsuarioID;
                comentarioToUpdate.Contenido = entity.Contenido;
                comentarioToUpdate.FechaComentario = entity.FechaComentario;
                comentarioToUpdate.ComentarioPadreID = entity.ComentarioPadreID;

                result = await base.Update(comentarioToUpdate);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = "Error al realizar el comentario";
                logger.LogError(result.Message, ex.ToString());
            }
            return result;
        }
        public async override Task<OperationResult> Remove(Comentarios entity)
        {
            OperationResult result = new OperationResult();
            try
            {
                result = await base.Remove(entity);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = "Error eliminando el comentario";
                logger.LogError(result.Message, ex.ToString());
            }
            return result;
        }
        public async override Task<OperationResult> GetAll()
        {
            OperationResult result = new OperationResult();
            try
            {
                var comentario = await socialNetwork_Context.Comentarios.OrderByDescending(comen => comen.ComentarioID).ToListAsync();
                var publicacion = await socialNetwork_Context.Publicaciones.ToListAsync();
                var usuario = await identity_Context.Users.ToListAsync();

                var data = (from comentarios in comentario
                               join publicaciones in publicacion on comentarios.PublicacionID equals publicaciones.PublicacionID
                               join user in usuario on comentarios.UsuarioID.ToString() equals user.Id.ToString()
                               select new ComentariosModels
                               {
                                   ComentarioID = comentarios.ComentarioID,
                                   PublicacionID = publicaciones.PublicacionID,
                                   UsuarioID = user.Id,
                                   UserName = user.UserName,
                                   Foto = user.Foto,
                                   Contenido = comentarios.Contenido,
                                   FechaComentario = comentarios.FechaComentario,
                                   ComentarioPadreID = comentarios.ComentarioID
                               }).ToList();
                result.Data = data;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = "Error al botener los comentarios";
                logger.LogError(result.Message, ex.ToString());
            }
            return result;
        }
        public async override Task<OperationResult> GetById(int id)
        {
            OperationResult result = new OperationResult();
            try
            {
                var comentario = await socialNetwork_Context.Comentarios.OrderByDescending(comen => comen.ComentarioID).ToListAsync();
                var publicacion = await socialNetwork_Context.Publicaciones.ToListAsync();
                var usuario = await identity_Context.Users.ToListAsync();

                var data = (from comentarios in comentario
                               join publicaciones in publicacion on comentarios.PublicacionID equals publicaciones.PublicacionID
                               join user in usuario on comentarios.UsuarioID.ToString() equals user.Id.ToString()
                               where comentarios.ComentarioID == id
                               select new ComentariosModels
                               {
                                   ComentarioID = comentarios.ComentarioID,
                                   PublicacionID = publicaciones.PublicacionID,
                                   UsuarioID = user.Id,
                                   UserName = user.UserName,
                                   Foto = user.Foto,
                                   Contenido = comentarios.Contenido,
                                   FechaComentario = comentarios.FechaComentario,
                                   ComentarioPadreID = comentarios.ComentarioID
                               }).FirstOrDefault();
                result.Data = data;

            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = "Error al botener el comentario";
                logger.LogError(result.Message, ex.ToString());
            }
            return result;
        }

        public async Task<List<Comentarios>> GetByPublicacionID(int publicacionId)
        {
            return await socialNetwork_Context.Comentarios
                .Where(c => c.PublicacionID == publicacionId)
                .ToListAsync();
        }


    }
}
