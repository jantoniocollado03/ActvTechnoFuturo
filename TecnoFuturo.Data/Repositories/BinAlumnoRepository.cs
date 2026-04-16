using MessagePack;
using TecnoFuturo.Core.Entities;
using TecnoFuturo.Core.Repositories;

namespace TecnoFuturo.Data;

public class BinAlumnoRepository : IAlumnoRepository
{
    private readonly string _filePath = Path.Combine(AppContext.BaseDirectory, "alumno.bin");
    private readonly Dictionary<string, Alumno> _alumnos = new();

    public BinAlumnoRepository()
    {
        Cargar();
    }

    private void Cargar()
    {
        try
        {
            if (!File.Exists(_filePath))
                return;

            var bytes = File.ReadAllBytes(_filePath);
            var lista = MessagePackSerializer.Deserialize<List<Alumno>>(bytes);

            if (lista == null) return;

            _alumnos.Clear();

            foreach (var alumno in lista)
            {
                _alumnos[alumno.Nif] = alumno;
            }
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Error al cargar alumnos binarios: {ex.Message}");
        }
    }

    private void Guardar()
    {
        var lista = _alumnos.Values.ToList();
        var bytes = MessagePackSerializer.Serialize(lista);
        File.WriteAllBytes(_filePath, bytes);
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