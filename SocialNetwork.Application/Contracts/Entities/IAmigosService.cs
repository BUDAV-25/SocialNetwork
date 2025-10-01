using SocialNetwork.Application.Base;
using SocialNetwork.Application.Core;
using SocialNetwork.Application.Dtos.Entities;
using SocialNetwork.Domain.Result;

namespace SocialNetwork.Application.Contracts.Entities
{
    public interface IAmigosService : IBaseService<ServiceResponse, AmigosDto>
    {
        public Task<ServiceResponse> FindFriendsAsync(string friendName);
        public Task<ServiceResponse> GetFriendsAsync();
        public Task<bool> FriendshipExistAsync(string friendId);
    }
}
