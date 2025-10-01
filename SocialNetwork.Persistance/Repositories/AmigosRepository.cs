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
    public sealed class AmigosRepository(SocialNetworkContext socialNetworkContext, IdentityContext identityContext, ILogger<AmigosRepository> logger,
        AmigosValidate amigosValidate) : BaseRepository<Amigos>(socialNetworkContext), IAmigosRepository
    {
        private readonly SocialNetworkContext socialNetwork_Context = socialNetworkContext;
        private readonly IdentityContext identity_Context = identityContext;
        private readonly AmigosValidate amigos_Validate = amigosValidate;
        private readonly ILogger<AmigosRepository> logger = logger;

        public async override Task<OperationResult> Save(Amigos entity)
        {
            OperationResult result = new OperationResult();
            try
            {
                amigos_Validate.AmigosValidatios(result, entity);
                
                result = await base.Save(entity);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = "Error al guardar el amigo";
                logger.LogError(result.Message, ex.ToString());
            }
            return result;
        }
        public async override Task<OperationResult> Update(Amigos entity)
        {
            OperationResult result = new OperationResult();
            try
            {
                amigos_Validate.AmigosValidatios(result, entity);

                Amigos? amigosToUpdate = await socialNetwork_Context.Amigos.FindAsync(entity.AmigoID);
                amigosToUpdate.UsuarioID1 = entity.UsuarioID1;
                amigosToUpdate.UsuarioID2 = entity.UsuarioID2;
                amigosToUpdate.FechaAmistad = entity.FechaAmistad;

                result = await base.Update(amigosToUpdate);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = "Error al actualizar el amigo";
                logger.LogError(result.Message, ex.ToString());
            }
            return result;
        }
        public async override Task<OperationResult> Remove(Amigos entity)
        {
            OperationResult result = new OperationResult();
            try
            {
                result = await base.Remove(entity);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = "Error eliminado el amigo";
                logger.LogError(result.Message, ex.ToString());
            }
            return result;
        }
        public async override Task<OperationResult> GetAll()
        {
            OperationResult result = new OperationResult();
            try
            {
                var amigos = await socialNetwork_Context.Amigos
                    .OrderByDescending(dbo => dbo.AmigoID)
                    .ToListAsync();

                var usuario = await identity_Context.Users
                    .ToListAsync();

                var datos = (from dbo in amigos
                             join user1 in usuario on dbo.UsuarioID1.ToString() equals user1.Id.ToString()
                             join user2 in usuario on dbo.UsuarioID2.ToString() equals user2.Id.ToString()

                             select new AmigosModel
                             {
                                 AmigoID = dbo.AmigoID,
                                 UsuarioID1 = user1.Id,
                                 UsuarioID2 = user2.Id,
                                 FechaAmistad = dbo.FechaAmistad

                             }).ToList();
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = "Error al obtener los amigos";
                logger.LogError(result.Message, ex.ToString());
            }
            return result;
        }
        public async override Task<OperationResult> GetById(int id)
        {
            OperationResult result = new OperationResult();
            try
            {
                var amigos = await socialNetwork_Context.Amigos
                    .OrderByDescending(dbo => dbo.AmigoID)
                    .ToListAsync();

                var usuario = await identity_Context.Users
                    .ToListAsync();

                var datos = (from dbo in amigos
                             join user1 in usuario on dbo.UsuarioID1.ToString() equals user1.Id.ToString()
                             join user2 in usuario on dbo.UsuarioID2.ToString() equals user2.Id.ToString()

                             select new AmigosModel
                             {
                                 AmigoID = dbo.AmigoID,
                                 UsuarioID1 = user1.Id,
                                 UsuarioID2 = user2.Id,
                                 FechaAmistad = dbo.FechaAmistad

                             }).FirstOrDefault();
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = "Error al obtener los amigos";
                logger.LogError(result.Message, ex.ToString());
            }
            return result;
        }

        public async Task<OperationResult> FindFriends(string friendName)
        {
            OperationResult result = new OperationResult();

            try
            {
                result.Data = await(from amigos in identity_Context.Users
                                    where amigos.Nombre.Contains(friendName)

                                    select new FindFriendsModelView
                                    {
                                        Id = amigos.Id,
                                        Nombre = amigos.Nombre,
                                        Apellido = amigos.Apellido,
                                        Foto = amigos.Foto,
                                        UserName = amigos.UserName

                                    }).AsNoTracking()
                                    .ToListAsync();
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = "Ha ocurrido un error buscando los amigos.";
                logger.LogError(result.Message, ex.ToString());
            }
            return result;
        }
        public async Task<bool> FriendshipExist(string userId, string friendId)
        {
            var relation = await socialNetwork_Context.Amigos
                .Where(a => (a.UsuarioID1 == userId && a.UsuarioID2 == friendId) ||
                (a.UsuarioID1 == friendId && a.UsuarioID2 == userId))
                .FirstOrDefaultAsync();

            return relation != null;
        }
        public async Task<OperationResult> GetFriends(string amigosId)
        {
            OperationResult result = new OperationResult();
            try
            {
                var amigos = await socialNetwork_Context.Amigos
                    .Where(a => a.UsuarioID1 == amigosId || a.UsuarioID2 == amigosId)
                    .ToListAsync();

                var usuariosAmigos = (from amigo in amigos
                                      join user in identity_Context.Users
                                      on (amigo.UsuarioID1 == amigosId ? amigo.UsuarioID2 : amigo.UsuarioID1) equals user.Id

                                      select new MyFriendsModelView
                                      {
                                          AmistadID = amigo.AmigoID,
                                          Foto = user.Foto,
                                          Nombre = user.Nombre,
                                          Apellido = user.Apellido,
                                          NombreUsuario = user.UserName,
                                          FechaAmistad = amigo.FechaAmistad

                                      })
                                      .ToList();

                result.Data = usuariosAmigos;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = "Error obtrniendo los amigos";
                logger.LogError(result.Message, ex.ToString());
            }
            return result;
        }
    }
}
