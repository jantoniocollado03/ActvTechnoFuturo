namespace TecnoFuturo.Core;

public record DTOs();

public record AlumnoDTO(string Nif, string Nombre, string Email, string Direccíon)
{
    public override string ToString()
    {
        return $"NIF ,,,,,,: {Nif}\nNOMBRE  ..: {Nombre}\nEMAIL ....: {Email}\nDIRECCION : {Direccíon}";
    }
}


public record ProfesorDTO(string Nombre, string Nif, string Email)
{
    public override string ToString()
    {
        return $"NOMBRE: {Nombre}\nNIF   : {Nif}\nEMAIL : {Email}";
    }
}

public record centroDTO(string Nombre, int CentroId, string Direccion, string Telefono)
{
    public override string ToString()
    {
        return $"-> Centro: {Nombre} [{CentroId}]\n-> Direccion: {Direccion}\n-> Telefono: {Telefono}";
    }
}