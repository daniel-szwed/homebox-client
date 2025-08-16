using Arbresoft.Homebox.Client.Application.Commands;
using Arbresoft.Homebox.Client.Application.Extensions;
using Arbresoft.Homebox.Client.Application.Models;
using Arbresoft.Homebox.Client.Domain.Interfaces;
using LanguageExt;
using LanguageExt.Common;
using MediatR;

namespace Arbresoft.Homebox.Client.Application.Handlers;

public class AddItemCommandHandler(IApiClient client) : IRequestHandler<AddItemCommand, Result<bool>>
{
    public async Task<Result<bool>> Handle(AddItemCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var endpoint = "api/v1/items";
            var payload = new
            {
                locationId = request.ParentId,
                name = request.Name,
                description = request.Description
            };
            var response = await client.PostAsync(endpoint, payload.ToJsonContent());
            var item = await response.DeserializeAsync<ItemCreateResponse>();

            if (item.IsNull())
            {
                return new Result<bool>(new Exception("Item creation failed"));
            }
            
            var photo = request.Photo;

            if (photo.Any())
            {
                var content = new MultipartFormDataContent();
                content.Add(new ByteArrayContent(photo, 0, photo.Length), "file", "file.jpg");
                content.Add(new StringContent("photo"), "type");
                content.Add(new StringContent($"{item!.Id}.jpg"), "name");
            
                await client.PostAsync($"api/v1/items/{item.Id}/attachments", content);
            }

            return true;
        }
        catch (Exception ex)
        {
            return new Result<bool>(ex);
        }
    }
}