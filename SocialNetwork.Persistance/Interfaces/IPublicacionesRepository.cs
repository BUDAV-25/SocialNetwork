using SocialNetwork.Domain.Entities.dbo;
using SocialNetwork.Domain.Repositories;
using SocialNetwork.Domain.Result;

namespace SocialNetwork.Persistance.Interfaces
{
    public interface IPublicacionesRepository : IBaseRepository<Publicaciones>
    {
        public Task<OperationResult> GetPostByMyFriends(string userId);
        public Task<OperationResult> MyPosts(string userId);
    }
}
