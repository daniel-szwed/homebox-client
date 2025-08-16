namespace Arbresoft.Homebox.Client.Domain.Interfaces;

public interface IApiClient
{
    Task<HttpResponseMessage> GetAsync(string url);
    Task<HttpResponseMessage> PostAsync(string url, HttpContent content);
}