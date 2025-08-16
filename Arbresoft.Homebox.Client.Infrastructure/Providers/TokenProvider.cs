using System.Net.Http.Headers;
using System.Net.Http.Json;
using Arbresoft.Homebox.Client.Application.Extensions;
using Arbresoft.Homebox.Client.Application.Specifications;
using Arbresoft.Homebox.Client.Domain;
using Arbresoft.Homebox.Client.Domain.Repositories;
using Arbresoft.Homebox.Client.Infrastructure.Extensions;

namespace Arbresoft.Homebox.Client.Infrastructure.Providers;

public class TokenProvider(IUnitOfWork unitOfWork) : ITokenProvider
{
    TokenResponse? _tokenResponse;
    
    public async Task<string> GetToken()
    {
        if (_tokenResponse is null || _tokenResponse.HasExpired())
        {
            _tokenResponse = await GetTokenFromApiAsync();
        }

        if (string.IsNullOrEmpty(_tokenResponse!.Token))
        {
            throw new Exception("Token not found");
        }

        return _tokenResponse.Token;
    }

    private async Task<TokenResponse?> GetTokenFromApiAsync()
    {
        var apiUrl = GetSettingByKey(SettingKeyNames.ApiUrl);
        var username = GetSettingByKey(SettingKeyNames.UserName);
        var password = GetSettingByKey(SettingKeyNames.Password);

        if (new[]{apiUrl, username, password}.Any(setting => setting is null))
        {
            return null;
        }
            
        using var httpClient = new HttpClient();
        httpClient.BaseAddress = new Uri(apiUrl?.Value!);
        var json = new
        {
            username = username?.Value, 
            password = password?.Value
        };
        var payload = JsonContent.Create(
            json, 
            json.GetType(), 
            MediaTypeHeaderValue.Parse("application/json"));

        var response = await httpClient.PostAsync("api/v1/users/login", payload);
        
        return await response.DeserializeAsync<TokenResponse>();
    }

    private Setting? GetSettingByKey(string key)
    {
        return unitOfWork
            .GetRepository<Setting>()
            .GetMany(new GetSettingByKeySpecification(key))
            .FirstOrDefault();
    }
}