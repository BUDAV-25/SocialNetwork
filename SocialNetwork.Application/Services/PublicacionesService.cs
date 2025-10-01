using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using SocialNetwork.Application.Contracts.Entities;
using SocialNetwork.Application.Core;
using SocialNetwork.Application.Dtos.Entities;
using SocialNetwork.Application.Helpers.web;
using SocialNetwork.Application.Model.ViewModel;
using SocialNetwork.Application.Response;
using SocialNetwork.Domain.Entities.dbo;
using SocialNetwork.Persistance.Interfaces;
using SocialNetwork.Persistance.Models;
using SocialNetwork.Persistance.Repositories;

namespace SocialNetwork.Application.Services
{
    public class PublicacionesService : IPublicacionesService
    {
        private readonly IPublicacionesRepository publicaciones_Repository;
        private readonly IComentariosRepository comentarios_Repository;
        private readonly ILogger<PublicacionesService> _logger;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly AuthenticationResponse _authentication;

        public PublicacionesService(IPublicacionesRepository publicacionesRepository, IComentariosRepository comentariosRepository, ILogger<PublicacionesService> logger, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
            publicaciones_Repository = publicacionesRepository;
            comentarios_Repository = comentariosRepository;
            _logger = logger;
            _mapper = mapper;
            _httpContextAccessor = httpContextAccessor;
            _authentication = _httpContextAccessor.HttpContext.Session.Get<AuthenticationResponse>("usuario");
        }

        public async Task<ServiceResponse> GetAllAsync()
        {
            ServiceResponse response = new ServiceResponse();
            try
            {
                var result = await publicaciones_Repository.GetAll();
                if (!result.Success)
                {
                    response.IsSuccess = result.Success;
                    response.Messages = result.Message;
                    return response;
                }
                response.Model = result.Data;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Messages = "Error al obtener las publicaciones";
                _logger.LogError(response.Messages, ex.ToString());
            }
            return response;
        }
        public async Task<ServiceResponse> GetByIDAsync(int id)
        {
            ServiceResponse response = new ServiceResponse();
            try
            {
                var result = await publicaciones_Repository.GetById(id);

                if (result.Success)
                {
                    var publicacionesModel = result.Data as PublicacionesModel;

                    if (publicacionesModel != null)
                    {
                        var publicacionesViewModel = _mapper.Map<PublicacionesViewModel>(publicacionesModel);
                        response.Model = publicacionesViewModel;
                    }
                    else
                    {
                        response.IsSuccess = false;
                        response.Messages = "No se encontró la publicación.";
                    }
                }
                else
                {
                    response.IsSuccess = result.Success;
                    response.Messages = result.Message;
                }
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Messages = "Error obteniendo la publicacion";
                _logger.LogError(response.Messages, ex.ToString());
            }
            return response;
        }
        public async Task<ServiceResponse> GetPostByMyFriends()
        {
            ServiceResponse response = new ServiceResponse();
            try
            {
                var authentication = _httpContextAccessor.HttpContext.Session.Get<AuthenticationResponse>("usuario");
                if (authentication == null)
                {
                    response.IsSuccess = false;
                    response.Messages = "Usuario no autenticado.";
                    return response;
                }

                var result = await publicaciones_Repository.GetPostByMyFriends(authentication.Id);
                if (!result.Success)
                {
                    response.IsSuccess = result.Success;
                    response.Messages = result.Message;
                    return response;
                }
                response.Model = result.Data;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Messages = "Error obteniendo las publicaciones de sus amigos";
                _logger.LogError(response.Messages, ex.ToString());
            }
            return response;
        }
        public async Task<ServiceResponse> MyPosts()
        {
            ServiceResponse response = new ServiceResponse();
            try
            {
                var authentication = _authentication.Id;

                if (authentication == null)
                {
                    response.IsSuccess = false;
                    response.Messages = "Usuario no autenticado.";
                    return response;
                }

                var result = await publicaciones_Repository.MyPosts(authentication);
                if (!result.Success)
                {
                    response.IsSuccess = result.Success;
                    response.Messages = result.Message;
                    return response;
                }
                response.Model = result.Data;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Messages = "Error obteniendo sus publicaciones";
                _logger.LogError(response.Messages, ex.ToString());
            }
            return response;
        }
        public async Task<ServiceResponse> RemoveAsync(PublicacionesDto dto)
        {
            ServiceResponse response = new ServiceResponse();
            try
            {
                // Obtener comentarios relacionados
                var comentariosRelacionados = await comentarios_Repository.GetByPublicacionID(dto.PublicacionID);

                // Eliminar todos los comentarios antes de eliminar la publicación
                if (comentariosRelacionados.Any())
                {
                    foreach (var comentario in comentariosRelacionados)
                    {
                        await comentarios_Repository.Remove(comentario);
                    }
                }

                // Eliminar la publicación
                Publicaciones publicaciones = new Publicaciones
                {
                    PublicacionID = dto.PublicacionID
                };

                var result = await publicaciones_Repository.Remove(publicaciones);

                response.IsSuccess = result.Success;
                response.Messages = result.Message;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Messages = "Error eliminando la publicación";
                _logger.LogError(response.Messages, ex.ToString());
            }

            return response;
        }


        public async Task<ServiceResponse> SaveAsync(PublicacionesDto dto)
        {
            ServiceResponse response = new ServiceResponse();
            try
            {
                dto.UsuarioID = _authentication.Id;
                var publicaciones = _mapper.Map<Publicaciones>(dto);
                var result = await publicaciones_Repository.Save(publicaciones);

                dto.PublicacionID = publicaciones.PublicacionID;
                response.Model = dto;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Messages = "Error al guardar la publicacion";
                _logger.LogError(response.Messages, ex.ToString());
            }
            return response;
        }
        public async Task<ServiceResponse> UpdateAsync(PublicacionesDto dto)
        {
            ServiceResponse response = new ServiceResponse();
            try
            {
                var resultGetBy = await publicaciones_Repository.GetById(dto.PublicacionID);
                if (!resultGetBy.Success)
                {
                    response.IsSuccess = resultGetBy.Success;
                    response.Messages = resultGetBy.Message;

                    return response;
                }
                dto.UsuarioID = _authentication.Id;
                var publicacion = _mapper.Map<Publicaciones>(dto);
                var result = await publicaciones_Repository.Update(publicacion);

                var dtoConvertion = _mapper.Map<PublicacionesDto>(publicacion);
                response.Model = dtoConvertion;
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Messages = "Error actualizando la publicacion.";
                _logger.LogError(response.Messages, ex.ToString());
            }
            return response;
        }
    }
}
