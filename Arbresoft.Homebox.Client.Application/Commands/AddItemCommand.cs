using LanguageExt.Common;
using MediatR;

namespace Arbresoft.Homebox.Client.Application.Commands;

public record AddItemCommand(
    string ParentId, 
    string Name, 
    string Description,
    byte[] Photo) : IRequest<Result<bool>>;