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
    public class AmigosService : IAmigosService
    {
        private readonly IAmigosRepository amigos_Repository;
        private readonly IMapper _mapper;
        private readonly ILogger<AmigosService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly AuthenticationResponse _authenticationResponse;

        public AmigosService(ILogger<AmigosService> logger, IHttpContextAccessor httpContextAccessor, AuthenticationResponse authenticationResponse,
            IAmigosRepository amigosRepository, IMapper mapper)
        {
            amigos_Repository = amigosRepository;
            _mapper = mapper;
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
            _authenticationResponse = _httpContextAccessor.HttpContext.Session.Get<AuthenticationResponse>("usuario"); ;
        }

        public async Task<ServiceResponse> FindFriendsAsync(string friendName)
        {
            ServiceResponse response = new ServiceResponse();
            try
            {
                var result = await amigos_Repository.FindFriends(friendName);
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
                response.Messages = "Error obteniendo el amigo";
                _logger.LogError(response.Messages, ex.ToString());
            }
            return response;
        }
        public async Task<bool> FriendshipExistAsync(string friendId)
        {
            string userId1 = _authenticationResponse.Id;

            var result = await amigos_Repository.FriendshipExist(userId1, friendId);
            return result;
        }
        public async Task<ServiceResponse> GetAllAsync()
        {
            ServiceResponse response = new ServiceResponse();
            try
            {
                var result = await amigos_Repository.GetAll();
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
                response.Messages = "Error obteniendo los amigos";
                _logger.LogError(response.Messages, ex.ToString());
            }
            return response;
        }
        public async Task<ServiceResponse> GetByIDAsync(int id)
        {
            ServiceResponse response = new ServiceResponse();
            try
            {
                var result = await amigos_Repository.GetById(id);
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
                response.Messages = "Error obteniendo el amigo";
                _logger.LogError(response.Messages, ex.ToString());
            }
            return response;
        }
        public async Task<ServiceResponse> GetFriendsAsync()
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

                var result = await amigos_Repository.GetFriends(authentication.Id);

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
                response.Messages = "Error al obtener sus amigos";
                _logger.LogError(response.Messages, ex.ToString());
            }
            return response;
        }
        public async Task<ServiceResponse> RemoveAsync(AmigosDto dto)
        {
            ServiceResponse response = new ServiceResponse();
            try
            {
                Amigos amigos = new Amigos();
                amigos.AmigoID = dto.AmigoID;

                var result = await amigos_Repository.Remove(amigos);
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Messages = "Error eliminando el amigo.";
                _logger.LogError(response.Messages, ex.ToString());
            }
            return response;
        }
        public async Task<ServiceResponse> SaveAsync(AmigosDto dto)
        {
            ServiceResponse response = new ServiceResponse();
            try
            {
                dto.UsuarioID1 = _authenticationResponse.Id;
                var amigo = _mapper.Map<Amigos>(dto);
                var result = await amigos_Repository.Save(amigo);
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Messages = "Error al guardar el amigo";
                _logger.LogError(response.Messages, ex.ToString());
            }
            return response;
        }
        public async Task<ServiceResponse> UpdateAsync(AmigosDto dto)
        {
            ServiceResponse response = new ServiceResponse();
            try
            {
                var resultEntity = await amigos_Repository.GetById(dto.AmigoID);
                if (!resultEntity.Success)
                {
                    response.IsSuccess = resultEntity.Success;
                    response.Messages = resultEntity.Message;
                    return response;
                }

                var amigo = _mapper.Map<Amigos>(dto);
                var result = await amigos_Repository.Update(amigo);
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Messages = "Error al actualizar el amigo";
                _logger.LogError(response.Messages, ex.ToString());
            }
            return response;
        }
    }
}
