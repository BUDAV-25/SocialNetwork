using SocialNetwork.Persistance.ModelView;

namespace SocialNetwork.Persistance.Models.ViewModel
{
    public class PostCommentViewModel
    {
        public IEnumerable<MyPostsModelView> MyPost { get; set; }
        public IEnumerable<ComentariosModels> Comentarios { get; set; }

    }
}
