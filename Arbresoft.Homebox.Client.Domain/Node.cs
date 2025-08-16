namespace Arbresoft.Homebox.Client.Domain;

public class Node
{
    public string? Id { get; set; }
    public string? Name { get; set; }
    public string? Type { get; set; }
    public Node[]? Children { get; set; }
}