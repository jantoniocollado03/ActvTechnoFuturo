using TecnoFuturo.Core.Entities;
using TecnoFuturo.Core.Repositories;

namespace TecnoFuturo.Data;

public class CsvProfesorRepository : IProfesorRepository
{
    
    
    private readonly string _filePath = "profesor.csv";
    private readonly Dictionary<string, Profesor> _profesores = new();
    
    public CsvProfesorRepository()
    {
        Cargar();
    }

    private void Cargar()
    {
        if (!File.Exists(_filePath)) return;
        
        var lineas =  File.ReadAllLines(_filePath);
        
        _profesores.Clear();

        foreach (var p in lineas)
        {
            if (string.IsNullOrWhiteSpace(p)) continue;
            
            var partes = p.Split(';');

            var profesor = new Profesor()
            {
                Nombre = partes[0],
                Nif = partes[1],
                Email = partes[2]
                
            };
            _profesores[profesor.Nif] = profesor;
        }
    }

    private void Guardar()
    {
        var lineas = _profesores.Values.Select(x => $"{x.Nombre};{x.Nif};{x.Email}").ToArray();
        
        File.WriteAllLines(_filePath, lineas);
    }
    
    
    
    
    public IReadOnlyList<Profesor> ObtenerProfesores()
    {
        return _profesores.Values.ToList();
    }

    public IReadOnlyList<Profesor> ObtenerProfesoresPorCentro(int centroId)
    {
        return _profesores.Values.Where(p => p.CentroId == centroId).ToList();
    }

    public Profesor? ObtenerProfesorPorNif(string nif)
    {
        return _profesores.GetValueOrDefault(nif);
    }

    public Profesor InsertarProfesor(Profesor profesor)
    {
        if (_profesores.ContainsKey(profesor.Nif)) throw new Exception("El profesor ya existe");

        _profesores[profesor.Nif] = profesor;
        Guardar();

        return profesor;
    }

    public Profesor ModificarProfesor(Profesor profesor)
    {
        if (!_profesores.ContainsKey(profesor.Nif)) throw new Exception("El profesor no existe");

        _profesores[profesor.Nif] = profesor;
        Guardar();

        return profesor;
    }

    public bool BorrarProfesor(string nif)
    {
        var eliminado = _profesores.Remove(nif);

        if (eliminado) Guardar();
        

        return eliminado;    }
}