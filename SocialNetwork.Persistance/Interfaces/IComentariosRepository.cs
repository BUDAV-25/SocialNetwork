using SocialNetwork.Domain.Entities.dbo;
using SocialNetwork.Domain.Repositories;

namespace SocialNetwork.Persistance.Interfaces
{
    public interface IComentariosRepository : IBaseRepository<Comentarios>
    {
        public Task<List<Comentarios>> GetByPublicacionID(int publicacionId);
    }
}
