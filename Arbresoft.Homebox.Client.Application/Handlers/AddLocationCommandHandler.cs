using Arbresoft.Homebox.Client.Application.Commands;
using Arbresoft.Homebox.Client.Application.Extensions;
using Arbresoft.Homebox.Client.Domain.Interfaces;
using LanguageExt.Common;
using MediatR;

namespace Arbresoft.Homebox.Client.Application.Handlers;

public class AddLocationCommandHandler(IApiClient apiClient) : IRequestHandler<AddLocationCommand, Result<bool>>
{
    public async Task<Result<bool>> Handle(AddLocationCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var endpoint = "api/v1/locations";
            var payload = new
            {
                parentId = request.ParentId,
                name = request.Name,
                description = request.Description,
            };
            await apiClient.PostAsync(endpoint, payload.ToJsonContent());

            return true;
        }
        catch (Exception ex)
        {
            return new Result<bool>(ex);
        }
    }
}