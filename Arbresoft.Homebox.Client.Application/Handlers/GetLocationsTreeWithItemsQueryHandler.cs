using Arbresoft.Homebox.Client.Application.Extensions;
using Arbresoft.Homebox.Client.Application.Queries;
using Arbresoft.Homebox.Client.Domain;
using Arbresoft.Homebox.Client.Domain.Interfaces;
using LanguageExt.Common;
using MediatR;

namespace Arbresoft.Homebox.Client.Application.Handlers;

public class GetLocationsTreeWithItemsQueryHandler(IApiClient apiClient) 
    : IRequestHandler<GetLocationsTreeWithItemsQuery, Result<Node[]>>
{
    public async Task<Result<Node[]>> Handle(GetLocationsTreeWithItemsQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var endpoint = "api/v1/locations/tree?withItems=true";
            var response = await apiClient.GetAsync(endpoint);

            return await response.DeserializeAsync<Node[]>() ?? [];
        }
        catch (Exception ex)
        {
            return new Result<Node[]>(ex);
        }
    }
}