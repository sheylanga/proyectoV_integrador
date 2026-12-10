using System.Security.Claims;

namespace DermaEcom.Mvc.Helpers;

public static class ClaimsPrincipalExtensions
{
    public static long? GetUsuarioId(this ClaimsPrincipal user)
    {
        string? raw = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return long.TryParse(raw, out long id) ? id : null;
    }

    public static long? GetClienteId(this ClaimsPrincipal user)
    {
        string? raw = user.FindFirstValue("ClienteId");
        return long.TryParse(raw, out long id) ? id : null;
    }

    public static string GetRolCodigo(this ClaimsPrincipal user)
        => user.FindFirstValue(ClaimTypes.Role) ?? "";
}
