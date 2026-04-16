using System.Text.Json;
using TecnoFuturo.Core.Entities;
using TecnoFuturo.Core.Repositories;

namespace TecnoFuturo.Data;

public class JsonModuloRepository : IModuloRepository
{
    private readonly string _filePath = "Modulo.json";
    private readonly Dictionary<int, Modulo> _modulos = new();
    

    public JsonModuloRepository()
    {
        Cargar();
    }
    
    private void Cargar()
    {
        try
        {
            if (!File.Exists(_filePath)) return;

            var json = File.ReadAllText(_filePath);
            var lista = JsonSerializer.Deserialize<List<Modulo>>(json);

            if (lista == null) return;

            _modulos.Clear();
            foreach (var p in lista)
            {
                _modulos[p.ModuloId] = p;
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
            var lista = _modulos.Values.ToList();

            var json = JsonSerializer.Serialize(lista, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }
        catch
        {
            
        }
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