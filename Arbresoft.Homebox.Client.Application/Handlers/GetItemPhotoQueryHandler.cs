using Arbresoft.Homebox.Client.Application.Extensions;
using Arbresoft.Homebox.Client.Application.Models;
using Arbresoft.Homebox.Client.Application.Queries;
using Arbresoft.Homebox.Client.Domain.Interfaces;
using LanguageExt.Common;
using MediatR;

namespace Arbresoft.Homebox.Client.Application.Handlers;

public class GetItemPhotoQueryHandler(IApiClient apiClient) 
    : IRequestHandler<GetItemPhotoQuery, Result<Stream>>
{
    public async Task<Result<Stream>> Handle(GetItemPhotoQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var endpoint = $"api/v1/items/{request.ItemId}";
            var itemResponse = await apiClient.GetAsync(endpoint);
            var item = await itemResponse.DeserializeAsync<Item?>();
            if (item?.Attachments == null)
            {
                return Stream.Null;
            }
            
            var attachmentId = item.Attachments
                .FirstOrDefault(a => a.Type == "photo")?.Id;

            if (attachmentId == null)
            {
                return Stream.Null;
            }
            
            endpoint = $"api/v1/items/{item.Id}/attachments/{attachmentId}";
            var attachmentResponse = await apiClient.GetAsync(endpoint);
                
            return await attachmentResponse.Content.ReadAsStreamAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            return new Result<Stream>(ex);
        }
    }
}