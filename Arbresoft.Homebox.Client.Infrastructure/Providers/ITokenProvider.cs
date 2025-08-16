namespace Arbresoft.Homebox.Client.Infrastructure.Providers;

public interface ITokenProvider
{
    Task<string> GetToken();
}