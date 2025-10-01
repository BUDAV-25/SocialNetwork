using SocialNetwork.Domain.Entities.dbo;
using SocialNetwork.Domain.Result;

namespace SocialNetwork.Persistance.Validate
{
    public class PublicacionesValidate
    {
        public OperationResult PublicacionesValidations(OperationResult result, Publicaciones publicaciones)
        {
            OperationResult SetError(string message)
            {
                result.Success = false;
                result.Message = message;
                return result;
            }

            if (publicaciones == null)
                SetError("La entida es requerida");
            if (string.IsNullOrEmpty(publicaciones.Contenido))
                SetError("El contenido es requerido");

            return result;
        }
    }
}
