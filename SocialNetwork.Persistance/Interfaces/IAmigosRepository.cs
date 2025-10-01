using SocialNetwork.Domain.Entities.dbo;
using SocialNetwork.Domain.Repositories;
using SocialNetwork.Domain.Result;

namespace SocialNetwork.Persistance.Interfaces
{
    public interface IAmigosRepository : IBaseRepository<Amigos>
    {
        Task<OperationResult> FindFriends(string friendName);
        Task<OperationResult> GetFriends(string amigos);
        Task<bool> FriendshipExist(string userId, string friendId);
    }
}
