using Arbresoft.Homebox.Client.Infrastructure.Providers;
using LanguageExt;

namespace Arbresoft.Homebox.Client.Infrastructure.Extensions;

public static class TokenResponseExtensions
{
    public static bool HasExpired(this TokenResponse response)
    {
        if (response.IsNull())
        {
            return false;
        }

        if (string.IsNullOrEmpty(response.ExpiresAt))
        {
            return false;
        }
        
        var now = DateTime.UtcNow;
        DateTimeOffset dto = DateTimeOffset.Parse(response.ExpiresAt);
        DateTime expirationTime = dto.UtcDateTime;
        
        return expirationTime > now;
    }
}