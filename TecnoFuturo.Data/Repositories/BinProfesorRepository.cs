using MessagePack;
using TecnoFuturo.Core.Repositories;

namespace TecnoFuturo.Data;

public class BinProfesorRepository : IProfesorRepository
{
    
    private readonly string _filePath = Path.Combine(AppContext.BaseDirectory, "profesor.bin");
    private readonly Dictionary<string, Profesor> _profesores = new();

    public BinProfesorRepository()
    {
        Cargar();
    }

    private void Cargar()
    {
        try
        {
            if (!File.Exists(_filePath)) return;

            var bytes = File.ReadAllBytes(_filePath);
            var lista = MessagePackSerializer.Deserialize<List<Profesor>>(bytes);

            if (lista == null) return;

            _profesores.Clear();

            foreach (var profesor in lista)
            {
                _profesores[profesor.Nif] = profesor;
            }
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Error al cargar los profesores binarios: {ex.Message}");
        }
    }

    private void Guardar()
    {
        var lista = _profesores.Values.ToList();
        var bytes = MessagePackSerializer.Serialize(lista);
        File.WriteAllBytes(_filePath, bytes);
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