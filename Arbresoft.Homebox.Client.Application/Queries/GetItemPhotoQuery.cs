using LanguageExt.Common;
using MediatR;

namespace Arbresoft.Homebox.Client.Application.Queries;

public record GetItemPhotoQuery(string ItemId) : IRequest<Result<Stream>>;