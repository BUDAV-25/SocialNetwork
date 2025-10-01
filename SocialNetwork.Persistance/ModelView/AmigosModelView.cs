using SocialNetwork.Persistance.Models;

namespace SocialNetwork.Persistance.ModelView
{
    public class AmigosModelView
    {
        public IEnumerable<MyFriendsModelView> Friends { get; set; }
        public IEnumerable<FindFriendsModelView> BuscadorFriends { get; set; }
        public IEnumerable<PublicacionesModel> Publicaciones { get; set; }
        public IEnumerable<ComentariosModels> Comments { get; set; }
    }
}
