using System.Net.Http.Json;

namespace Arbresoft.Homebox.Client.Application.Extensions;

public static class PayloadExtensions
{
    public static JsonContent ToJsonContent(this object payload)
    {
        return JsonContent.Create(payload);
    }
}