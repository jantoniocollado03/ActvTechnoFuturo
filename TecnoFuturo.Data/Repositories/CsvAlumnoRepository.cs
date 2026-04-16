using TecnoFuturo.Core.Entities;
using TecnoFuturo.Core.Repositories;

namespace TecnoFuturo.Data;

public class CsvAlumnoRepository : IAlumnoRepository
{
    
    private readonly string _filePath = "Alumno.csv";
    private readonly Dictionary<string, Alumno> _alumnos = new();
    
    public CsvAlumnoRepository()
    {
        Cargar();
    }

    private void Cargar()
    {
        if (!File.Exists(_filePath)) return;
        
        var lineas =  File.ReadAllLines(_filePath);
        
        _alumnos.Clear();

        foreach (var p in lineas)
        {
            if (string.IsNullOrWhiteSpace(p)) continue;
            
            var partes = p.Split(';');

            var alumno = new Alumno()
            {
                Nif = partes[0],
                Nombre = partes[1],
                Email = partes[2],
                Direccíon = partes[3]
            };
            _alumnos[alumno.Nif] = alumno;
        }
    }

    private void Guardar()
    {
        var lineas = _alumnos.Values.Select(x => $"{x.Nif};{x.Nombre};{x.Email};{x.Direccíon}").ToArray();
        
        File.WriteAllLines(_filePath, lineas);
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
        if (_alumnos.ContainsKey(alumno.Nif)) throw new Exception("El alumno ya existe");

        _alumnos[alumno.Nif] = alumno;
        Guardar();

        return alumno;
    }

    public Alumno ModificarAlumno(Alumno alumno)
    {
        if (!_alumnos.ContainsKey(alumno.Nif)) throw new Exception("El alumno no existe");

        _alumnos[alumno.Nif] = alumno;
        Guardar();

        return alumno;
    }

    public bool BorrarAlumno(string nif)
    {
        var eliminado = _alumnos.Remove(nif);

        if (eliminado)
            Guardar();

        return eliminado;
    }
}