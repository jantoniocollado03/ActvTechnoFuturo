using TecnoFuturo.Core.Entities;
using TecnoFuturo.Core.Repositories;

namespace TecnoFuturo.Data;

public class CsvModuloRepository : IModuloRepository
{
    
    
    private readonly string _filePath = "Modulo.csv";
    private readonly Dictionary<int, Modulo> _modulos = new();
    
    public CsvModuloRepository()
    {
        Cargar();
    }

    private void Cargar()
    {
        if (!File.Exists(_filePath)) return;
        
        var lineas =  File.ReadAllLines(_filePath);
        
        _modulos.Clear();

        foreach (var p in lineas)
        {
            if (string.IsNullOrWhiteSpace(p)) continue;
            
            var partes = p.Split(';');

            var modulo = new Modulo()
            {
                ModuloId = int.Parse(partes[0]),
                Nombre = partes[1],
                Horas = int.Parse(partes[2])
                
            };
            _modulos[modulo.ModuloId] = modulo;
        }
    }

    private void Guardar()
    {
        var lineas = _modulos.Values.Select(x => $"{x.ModuloId};{x.Nombre};{x.Horas}").ToArray();
        
        File.WriteAllLines(_filePath, lineas);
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
        if (_modulos.ContainsKey(modulo.ModuloId)) throw new Exception("El modulo ya existe");

        _modulos[modulo.ModuloId] = modulo;
        Guardar();

        return modulo;
    }

    public Modulo ModificarModulo(Modulo modulo)
    {
        if (!_modulos.ContainsKey(modulo.ModuloId)) throw new Exception("El modulo no existe");

        _modulos[modulo.ModuloId] = modulo;
        Guardar();

        return modulo;
    }

    public bool BorrarModulo(int id)
    {
        var eliminado = _modulos.Remove(id);

        if (eliminado) Guardar();

        return eliminado;
    }
}