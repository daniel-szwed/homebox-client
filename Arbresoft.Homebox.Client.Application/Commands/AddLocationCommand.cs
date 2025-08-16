using LanguageExt.Common;
using MediatR;

namespace Arbresoft.Homebox.Client.Application.Commands;

public record AddLocationCommand(
    string ParentId,
    string Name,
    string Description) : IRequest<Result<bool>>;