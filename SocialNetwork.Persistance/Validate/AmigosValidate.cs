using SocialNetwork.Domain.Entities.dbo;
using SocialNetwork.Domain.Result;

namespace SocialNetwork.Persistance.Validate
{
    public class AmigosValidate
    {
        public OperationResult AmigosValidatios(OperationResult result, Amigos amigos)
        {
            OperationResult SetError(string message)
            {
                result.Success = false;
                result.Message = message;
                return result;
            }

            if (amigos == null)
                SetError("La entida es requerida");
            if (string.IsNullOrEmpty(amigos.UsuarioID1) || string.IsNullOrEmpty(amigos.UsuarioID2))
                SetError("Los usuarios son requeridos");

            return result;
        }
    }
}
