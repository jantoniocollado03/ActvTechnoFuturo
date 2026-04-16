using System.Text.Json;
using TecnoFuturo.Core.Entities;
using TecnoFuturo.Core.Repositories;

namespace TecnoFuturo.Data;

public class JsonAlumnoRepository : IAlumnoRepository
{
    private readonly string _filePath = "Alumno.json";
    private readonly Dictionary<string, Alumno> _alumnos = new();
    

    public JsonAlumnoRepository()
    {
        Cargar();
    }
    
    private void Cargar()
    {
        try
        {
            if (!File.Exists(_filePath)) return;

            var json = File.ReadAllText(_filePath);
            var lista = JsonSerializer.Deserialize<List<Alumno>>(json);

            if (lista == null) return;

            _alumnos.Clear();
            foreach (var p in lista)
            {
                _alumnos[p.Nif] = p;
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
            var lista = _alumnos.Values.ToList();

            var json = JsonSerializer.Serialize(lista, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }
        catch
        {
            
        }
    }

    public IReadOnlyList<Alumno> ObtenerAlumnos()
    {
        return _alumnos.Values.ToList();
    }

    public IReadOnlyList<Alumno> ObtenerAlumnosPorCicloFormativo(string cicloFormativoId)
    {
        return _alumnos.Values.Where(alumno => alumno.CicloFormativoId == cicloFormativoId).ToList();
    }

    public IReadOnlyList<Alumno> ObtenerAlumnosPorCentro(int centroId)
    {
        return _alumnos.Values.Where(alumno => alumno.CentroId == centroId).ToList();
    }

    public Alumno? ObtenerAlumnoPorNif(string nif)
    {
        return _alumnos.GetValueOrDefault(nif);
    }

    public Alumno InsertarAlumno(Alumno alumno)
    {
        if (_alumnos.ContainsKey(alumno.Nif)) throw new Exception("el alumno ya existe");
        _alumnos[alumno.Nif] = alumno;
        Guardar();
        return alumno;
    }

    public Alumno ModificarAlumno(Alumno alumno)
    {
        if (!_alumnos.ContainsKey(alumno.Nif)) throw new Exception("el alumno no existe");
        _alumnos[alumno.Nif] = alumno;
        Guardar();
        return alumno;
    }

    public bool BorrarAlumno(string nif)
    {
        var borrar = _alumnos.Remove(nif);
        if (borrar) Guardar();
        return borrar;
    }
}