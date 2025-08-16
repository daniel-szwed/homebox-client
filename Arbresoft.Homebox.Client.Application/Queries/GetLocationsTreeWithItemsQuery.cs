using Arbresoft.Homebox.Client.Domain;
using LanguageExt.Common;
using MediatR;

namespace Arbresoft.Homebox.Client.Application.Queries;

public record GetLocationsTreeWithItemsQuery() : IRequest<Result<Node[]>>;