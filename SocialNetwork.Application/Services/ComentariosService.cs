using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using SocialNetwork.Application.Contracts.Entities;
using SocialNetwork.Application.Core;
using SocialNetwork.Application.Dtos.Entities;
using SocialNetwork.Application.Helpers.web;
using SocialNetwork.Application.Response;
using SocialNetwork.Domain.Entities.dbo;
using SocialNetwork.Persistance.Interfaces;

namespace SocialNetwork.Application.Services
{
    public class ComentariosService : IComentariosService
    {
        private readonly IComentariosRepository comentarios_Repository;
        private readonly ILogger<ComentariosService> _logger;
        private readonly IMapper _mapper;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly AuthenticationResponse _authentication;

        public ComentariosService(IComentariosRepository comentariosRepository, ILogger<ComentariosService> logger, IMapper mapper, IHttpContextAccessor httpContextAccessor)
        {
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
                var result = await comentarios_Repository.GetAll();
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
                response.Messages = "Error al obtener los comentarios";
                _logger.LogError(response.Messages, ex.ToString());
            }
            return response;
        }
        public async Task<ServiceResponse> GetByIDAsync(int id)
        {
            ServiceResponse response = new ServiceResponse();
            try
            {
                var result = await comentarios_Repository.GetById(id);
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
                response.Messages = "Error al obtener el comentario";
                _logger.LogError(response.Messages, ex.ToString());
            }
            return response;
        }
        public async Task<ServiceResponse> RemoveAsync(ComentariosDto dto)
        {
            ServiceResponse response = new ServiceResponse();
            try
            {
                Comentarios comentarios = new Comentarios();

                comentarios.ComentarioID = dto.ComentarioID;

                var result = await comentarios_Repository.Remove(comentarios);
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Messages = "Error eliminando el comentario";
                _logger.LogError(response.Messages, ex.ToString());
            }
            return response;
        }
        public async Task<ServiceResponse> SaveAsync(ComentariosDto dto)
        {
            ServiceResponse response = new ServiceResponse();
            try
            {
                dto.UsuarioID = _authentication.Id;
                var comentarios = _mapper.Map<Comentarios>(dto);
                var result = await comentarios_Repository.Save(comentarios);
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Messages = "Error al guardar el comentario";
                _logger.LogError(response.Messages, ex.ToString());
            }
            return response;
        }
        public async Task<ServiceResponse> UpdateAsync(ComentariosDto dto)
        {
            ServiceResponse response = new ServiceResponse();
            try
            {
                var resultEntity = await comentarios_Repository.GetById(dto.ComentarioID);
                if (!resultEntity.Success)
                {
                    response.IsSuccess = resultEntity.Success;
                    response.Messages = resultEntity.Message;
                    return response;
                }

                var comentarios = _mapper.Map<Comentarios>(dto);
                var result = await comentarios_Repository.Update(comentarios);
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Messages = "Error al actualizar el comentario";
                _logger.LogError(response.Messages, ex.ToString());
            }
            return response;
        }
    }
}
