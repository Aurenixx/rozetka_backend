using System.Security.Claims;

namespace backend_rozetka.Helpers;

public static class CurrentUserHelper
{
    public static int? GetCustomerId(this ClaimsPrincipal user)
    {
        var value = user.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? user.FindFirstValue("sub");

        return int.TryParse(value, out var id) ? id : null;
    }
}
