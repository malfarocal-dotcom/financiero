using System.Data;
using System.Data.Common;
using PrestamosFinancieros.Dominio.Entidades;
using PrestamosFinancieros.Dominio.ObjetosValor;
using PrestamosFinancieros.Persistencia.Excepciones;

namespace PrestamosFinancieros.Persistencia.Mapeadores;

/// <summary>Mapea el JOIN ReferenciasPersonales-Personas.</summary>
public static class MapeadorReferenciaPersonalDataReader
{
    public static ReferenciaPersonal Mapear(IDataRecord record)
    {
        try
        {
            return ReferenciaPersonal.Reconstruir(
                ReferenciaPersonalId.Crear(Texto(record, "ReferenciaID")),
                ClienteId.Crear(Texto(record, "ReferenciaClienteID")),
                MapeadorPersonaDataReader.Mapear(record),
                Texto(record, "ReferenciaParentesco"),
                Texto(record, "ReferenciaDescripcion"));
        }
        catch (Exception ex) when (ex is not ExcepcionPersistencia)
        {
            throw new ExcepcionPersistencia("Error al mapear la referencia personal y su persona.", ex);
        }
    }

    public static async Task<IReadOnlyList<ReferenciaPersonal>> MapearListaAsync(DbDataReader reader, CancellationToken cancellationToken = default)
    {
        var lista = new List<ReferenciaPersonal>();
        while (await reader.ReadAsync(cancellationToken))
            lista.Add(Mapear(reader));
        return lista;
    }

    private static string Texto(IDataRecord record, string columna) =>
        Convert.ToString(record.GetValue(record.GetOrdinal(columna)))!.Trim();
}
