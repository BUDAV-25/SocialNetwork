using Microsoft.EntityFrameworkCore;
using SocialNetwork.Domain.Entities.dbo;

namespace SocialNetwork.Persistance.Context
{
    public class SocialNetworkContext : DbContext
    {
        public SocialNetworkContext(DbContextOptions<SocialNetworkContext> options) : base(options) { }

        #region "Amigos"
        public DbSet<Amigos> Amigos { get; set; }
        #endregion
        #region "Comentarios"
        public DbSet<Comentarios> Comentarios { get; set; }
        #endregion
        #region "Publicaciones"
        public DbSet<Publicaciones> Publicaciones { get; set; }
        #endregion
    }
}
