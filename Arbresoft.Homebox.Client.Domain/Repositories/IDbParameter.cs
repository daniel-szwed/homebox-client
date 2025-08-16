namespace Arbresoft.Homebox.Client.Domain.Repositories;

public interface IDbParameter
{
    public string Name { get; }
    public object Value { get; }
}