using System.Security.Claims;

namespace TuProyectoApi.Helpers;

public static class TokenHelper
{
    public static int GetOwnerIdFromToken(ClaimsPrincipal user)
    {
        var idClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(idClaim, out var id) ? id : 0;
    }
}
