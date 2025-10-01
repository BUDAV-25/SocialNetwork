using SocialNetwork.Domain.Entities.dbo;
using SocialNetwork.Domain.Result;

namespace SocialNetwork.Persistance.Validate
{
    public class ComentariosValidate
    {
        public OperationResult ComentariosValidations(OperationResult result, Comentarios comentarios)
        {
            OperationResult SetError(string message)
            {
                result.Success = false;
                result.Message = message;
                return result;
            }

            if (comentarios == null)
                SetError("La entida es requerida");
            if (comentarios.PublicacionID <= 0)
                SetError("La publicacion es requerida");
            if (string.IsNullOrEmpty(comentarios.Contenido))
                SetError("El contenido es requerido");

            return result;
        }
    }
}
