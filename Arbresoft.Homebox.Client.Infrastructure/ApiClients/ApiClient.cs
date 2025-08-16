using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Arbresoft.Homebox.Client.Application.Specifications;
using Arbresoft.Homebox.Client.Domain;
using Arbresoft.Homebox.Client.Domain.Interfaces;
using Arbresoft.Homebox.Client.Domain.Repositories;
using Arbresoft.Homebox.Client.Infrastructure.Providers;

namespace Arbresoft.Homebox.Client.Infrastructure.ApiClients;

public class ApiClient(
    IUnitOfWork unitOfWork,
    ITokenProvider tokenProvider) : IApiClient
{
    private Setting? _apiUrl;

    public async Task<HttpResponseMessage> GetAsync(string url)
    {
        using var client = await GetClient();
        
        return await client.GetAsync(url);
    }

    public async Task<HttpResponseMessage> PostAsync(string url, HttpContent content)
    {
        using var client = await GetClient();
        
        return await client.PostAsync(url, content);
    }
    
    private async Task<HttpClient> GetClient()
    {
        var token = await tokenProvider.GetToken();
        var handler = new HttpClientHandler();
        var client = new HttpClient(handler);
        client.BaseAddress = new Uri(GetApiUrl());
        client.DefaultRequestHeaders.Add("Authorization", token);

        return client;
    }
    
    private string GetApiUrl()
    {
        if (_apiUrl == null)
        {
            _apiUrl = unitOfWork
                    .GetRepository<Setting>()
                    .GetMany(new GetSettingByKeySpecification(SettingKeyNames.ApiUrl))
                    .FirstOrDefault();
        }

        return _apiUrl?.Value ?? string.Empty;
    }
}
