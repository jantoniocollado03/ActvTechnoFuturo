using MessagePack;
using TecnoFuturo.Core.Entities;
using TecnoFuturo.Core.Repositories;

namespace TecnoFuturo.Data;

public class BinCentroRepository : ICentroRepository
{
    private readonly string _filePath = Path.Combine(AppContext.BaseDirectory, "centros.bin");
    private readonly Dictionary<int, Centro> _centros = new();

    public BinCentroRepository()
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
            var lista = MessagePackSerializer.Deserialize<List<Centro>>(bytes);

            if (lista == null)
                return;

            _centros.Clear();

            foreach (var centro in lista)
            {
                _centros[centro.CentroId] = centro;
            }
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Error al cargar centros binarios: {ex.Message}");
        }
    }

    private void Guardar()
    {
        var lista = _centros.Values.ToList();
        var bytes = MessagePackSerializer.Serialize(lista);
        File.WriteAllBytes(_filePath, bytes);
    }
    
    public IReadOnlyList<Centro> ObtenerCentros()
    {
        return _centros.Values.ToList();
    }

    public Centro? ObtenerCentroPorId(int id)
    {
        return _centros.GetValueOrDefault(id);
    }

    public Centro InsertarCentro(Centro centro)
    {
        if (_centros.ContainsKey(centro.CentroId)) throw new Exception("el centro ya existe");
        _centros[centro.CentroId] = centro;
        Guardar();
        return centro;
    }

    public Centro ModificarCentro(Centro centro)
    {
        if (!_centros.ContainsKey(centro.CentroId)) throw new Exception("el centro no existe");
        _centros[centro.CentroId] = centro;
        Guardar();
        return centro;
    }

    public bool BorrarCentro(int id)
    {
        var borrar = _centros.Remove(id);
        if (borrar) Guardar();
        return borrar;
    }
}