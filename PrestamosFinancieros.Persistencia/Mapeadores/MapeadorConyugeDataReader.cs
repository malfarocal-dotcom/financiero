using System.Data;
using System.Data.Common;
using PrestamosFinancieros.Dominio.Entidades;
using PrestamosFinancieros.Dominio.ObjetosValor;
using PrestamosFinancieros.Persistencia.Excepciones;

namespace PrestamosFinancieros.Persistencia.Mapeadores;

/// <summary>Mapea el JOIN Conyugues-Personas al agregado de dominio.</summary>
public static class MapeadorConyugeDataReader
{
    public static Conyuge Mapear(IDataRecord record)
    {
        try
        {
            return Conyuge.Reconstruir(
                ConyugeId.Crear(Texto(record, "ConyugueID")),
                ClienteId.Crear(Texto(record, "ConyugueClienteID")),
                MapeadorPersonaDataReader.Mapear(record));
        }
        catch (Exception ex) when (ex is not ExcepcionPersistencia)
        {
            throw new ExcepcionPersistencia("Error al mapear el cónyuge y su persona.", ex);
        }
    }

    public static async Task<IReadOnlyList<Conyuge>> MapearListaAsync(DbDataReader reader, CancellationToken cancellationToken = default)
    {
        var lista = new List<Conyuge>();
        while (await reader.ReadAsync(cancellationToken))
            lista.Add(Mapear(reader));
        return lista;
    }

    private static string Texto(IDataRecord record, string columna) =>
        Convert.ToString(record.GetValue(record.GetOrdinal(columna)))!.Trim();
}
