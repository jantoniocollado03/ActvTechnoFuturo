using MessagePack;
using TecnoFuturo.Core.Entities;
using TecnoFuturo.Core.Repositories;

namespace TecnoFuturo.Data;

public class BinModuloRepository : IModuloRepository
{
    
    private readonly string _filePath = Path.Combine(AppContext.BaseDirectory, "modulo.bin");
    private readonly Dictionary<int, Modulo> _modulos = new();

    public BinModuloRepository()
    {
        Cargar();
    }

    private void Cargar()
    {
        try
        {
            if (!File.Exists(_filePath)) return;

            var bytes = File.ReadAllBytes(_filePath);
            var lista = MessagePackSerializer.Deserialize<List<Modulo>>(bytes);

            if (lista == null) return;

            _modulos.Clear();

            foreach (var modulo in lista)
            {
                _modulos[modulo.ModuloId] = modulo;
            }
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Error al cargar los modulos binarios: {ex.Message}");
        }
    }

    private void Guardar()
    {
        var lista = _modulos.Values.ToList();
        var bytes = MessagePackSerializer.Serialize(lista);
        File.WriteAllBytes(_filePath, bytes);
    }
    
    
    public IReadOnlyList<Modulo> ObtenerModulos()
    {
        return _modulos.Values.ToList();
    }

    public IReadOnlyList<Modulo> ObtenerModulosPorCicloFormativo(string cicloFormativoId)
    {
        return _modulos.Values.Where(m => m.CicloFormativoId == cicloFormativoId).ToList();
    }

    public IReadOnlyList<Modulo> ObtenerModulosPorProfesor(string profesorNif)
    {
        return _modulos.Values.Where(m => m.ProfesorNif == profesorNif).ToList();
    }

    public Modulo? ObtenerModuloPorId(int id)
    {
        return _modulos.GetValueOrDefault(id);
    }

    public Modulo InsertarModulo(Modulo modulo)
    {
        if (_modulos.ContainsKey(modulo.ModuloId)) throw new Exception("el modulo ya existe");
        _modulos[modulo.ModuloId] = modulo;
        Guardar();
        return modulo;
    }

    public Modulo ModificarModulo(Modulo modulo)
    {
        if (!_modulos.ContainsKey(modulo.ModuloId)) throw new Exception("el modulo no existe");
        _modulos[modulo.ModuloId] = modulo;
        Guardar();
        return modulo;
    }

    public bool BorrarModulo(int id)
    {
        var borrar = _modulos.Remove(id);
        if (borrar) Guardar();
        return borrar;
    }
}