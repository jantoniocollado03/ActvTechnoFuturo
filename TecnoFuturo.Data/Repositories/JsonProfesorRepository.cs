using System.Text.Json;
using TecnoFuturo.Core.Entities;
using TecnoFuturo.Core.Repositories;

namespace TecnoFuturo.Data;

public class JsonProfesorRepository : IProfesorRepository
{
    
    private readonly string _filePath = "Profesor.json";
    private readonly Dictionary<string, Profesor> _profesores = new();
    

    public JsonProfesorRepository()
    {
        Cargar();
    }
    
    private void Cargar()
    {
        try
        {
            if (!File.Exists(_filePath)) return;

            var json = File.ReadAllText(_filePath);
            var lista = JsonSerializer.Deserialize<List<Profesor>>(json);

            if (lista == null) return;

            _profesores.Clear();
            foreach (var p in lista)
            {
                _profesores[p.Nif] = p;
            }
        }
        catch
        {
            
        }
    }

    private void Guardar()
    {
        try
        {
            var lista = _profesores.Values.ToList();

            var json = JsonSerializer.Serialize(lista, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }
        catch
        {
            
        }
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
        if (_profesores.ContainsKey(profesor.Nif)) throw new Exception("el profesor ya existe");
        _profesores[profesor.Nif] = profesor;
        Guardar();
        return profesor;
    }

    public Profesor ModificarProfesor(Profesor profesor)
    {
        if (!_profesores.ContainsKey(profesor.Nif)) throw new Exception("el profesor no existe");
        _profesores[profesor.Nif] = profesor;
        Guardar();
        return profesor;
    }

    public bool BorrarProfesor(string nif)
    {
        var borrar = _profesores.Remove(nif);
        if (borrar) Guardar();
        return borrar;
    }
}