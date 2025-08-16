using System.Text.Json;

namespace Arbresoft.Homebox.Client.Application.Extensions;

public static class HttpResponseMessageExtensions
{
    public static async Task<T?> DeserializeAsync<T>(this HttpResponseMessage response)
    {
        var content = await response.Content.ReadAsStringAsync();
        var serializerOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    
        return JsonSerializer.Deserialize<T>(content, serializerOptions);
    }
}