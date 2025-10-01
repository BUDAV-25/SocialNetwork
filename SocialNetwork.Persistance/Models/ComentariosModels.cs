namespace SocialNetwork.Persistance.Models
{
    public class ComentariosModels
    {
        public int ComentarioID { get; set; }
        public int PublicacionID { get; set; }
        public string UsuarioID { get; set; }
        public string UserName { get; set; }
        public string Foto { get; set; }
        public string Contenido { get; set; }
        public DateTime? FechaComentario { get; set; }
        public int ComentarioPadreID { get; set; }
    }
}
