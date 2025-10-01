namespace SocialNetwork.Persistance.ModelView
{
    public class MyPostsModelView
    {
        public int PublicacionID { get; set; }
        public string UserName { get; set; }
        public string FotoUsuario { get; set; }
        public string Contenido { get; set; }
        public DateTime? FechaPublicacion { get; set; }
        public string Imagen {  get; set; }
        public string Video { get; set; }
    }
}
