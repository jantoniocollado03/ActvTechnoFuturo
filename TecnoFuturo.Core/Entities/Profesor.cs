using TecnoFuturo.Core.Helpers;
using MessagePack;

[MessagePackObject]
public class Profesor : Persona, IInfoDetallada
{
    [Key(5)]
    public int CentroId { get; set; }
    
    public string ObtenerFicha()
    {
        return $"NOMBRE: {Nombre}\nNIF   : {Nif}\nEMAIL : {Email}";
    }
}
