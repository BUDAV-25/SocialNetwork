using SocialNetwork.Application.Base;
using SocialNetwork.Application.Core;
using SocialNetwork.Application.Dtos.Entities;

namespace SocialNetwork.Application.Contracts.Entities
{
    public interface IPublicacionesService : IBaseService<ServiceResponse, PublicacionesDto>
    {
        public Task<ServiceResponse> GetPostByMyFriends();
        public Task<ServiceResponse> MyPosts();
    }
}
