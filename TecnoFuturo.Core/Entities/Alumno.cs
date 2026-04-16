
using TecnoFuturo.Core.Helpers;
using MessagePack;

[MessagePackObject]

public class Alumno : Persona, IInfoDetallada
{
    [Key(5)]
    public int CentroId { get; set; }
    [Key(6)]
    public string CicloFormativoId { get; set; } = null!;
    
    public string ObtenerFicha()
    {
        return $"NIF ,,,,,,: {Nif}\nNOMBRE  ..: {Nombre}\nEMAIL ....: {Email}\nDIRECCION : {Direccíon}";
    }
}