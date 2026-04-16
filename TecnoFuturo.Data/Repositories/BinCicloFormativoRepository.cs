using MessagePack;
using TecnoFuturo.Core.Entities;
using TecnoFuturo.Core.Repositories;

namespace TecnoFuturo.Data;

public class BinCicloFormativoRepository : ICicloFormativoRepository
{
    private readonly string _filePath = Path.Combine(AppContext.BaseDirectory, "ciclo.bin");
    private readonly Dictionary<string, CicloFormativo> _ciclosFormativos = new();

    public BinCicloFormativoRepository()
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
            var lista = MessagePackSerializer.Deserialize<List<CicloFormativo>>(bytes);

            if (lista == null) return;

            _ciclosFormativos.Clear();

            foreach (var ciclo in lista)
            {
                _ciclosFormativos[ciclo.CicloFormativoId] = ciclo;
            }
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Error al cargar los ciuclos binarios: {ex.Message}");
        }
    }

    private void Guardar()
    {
        var lista = _ciclosFormativos.Values.ToList();
        var bytes = MessagePackSerializer.Serialize(lista);
        File.WriteAllBytes(_filePath, bytes);
    }
    
    public IReadOnlyList<CicloFormativo> ObtenerCiclosFormativos()
    {
        return _ciclosFormativos.Values.ToList();
    }

    public IReadOnlyList<CicloFormativo> ObtenerCiclosFormativosPorCentro(int centroId)
    {
        return _ciclosFormativos.Values.Where(c => c.CentroId == centroId).ToList();
    }

    public CicloFormativo? ObtenerCicloFormativoPorId(string id)
    {
        return _ciclosFormativos.GetValueOrDefault(id);
    }

    public CicloFormativo InsertarCicloFormativo(CicloFormativo cicloFormativo)
    {
        if (_ciclosFormativos.ContainsKey(cicloFormativo.CicloFormativoId)) throw new Exception("el ciclo ya existe");
        _ciclosFormativos[cicloFormativo.CicloFormativoId] = cicloFormativo;
        Guardar();
        return cicloFormativo;
    }

    public CicloFormativo ModificarCicloFormativo(CicloFormativo cicloFormativo)
    {
        if (!_ciclosFormativos.ContainsKey(cicloFormativo.CicloFormativoId)) throw new Exception("el ciclo no existe");
        _ciclosFormativos[cicloFormativo.CicloFormativoId] = cicloFormativo;
        Guardar();
        return cicloFormativo;
    }

    public bool BorrarCicloFormativo(string id)
    {
        var borrar = _ciclosFormativos.Remove(id);
        if (borrar) Guardar();
        return borrar;
    }
    
    
}