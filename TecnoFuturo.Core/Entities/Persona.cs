

using MessagePack;

[MessagePackObject]
public class Persona
{
    [Key(0)]
    public string Nif { get; set; } = null!;
    [Key(1)]
    public string Nombre { get; set; } = null!;
    [Key(2)]
    public string Direccíon { get; set; }
    [Key(3)]
    public string Email { get; set; }
    [Key(4)]
    public string Telefono { get; set; }
}