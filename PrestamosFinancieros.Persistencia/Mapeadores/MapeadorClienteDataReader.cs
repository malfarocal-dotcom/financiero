using System.Data;
using System.Data.Common;
using PrestamosFinancieros.Dominio.Entidades;
using PrestamosFinancieros.Dominio.Enums;
using PrestamosFinancieros.Dominio.ObjetosValor;
using PrestamosFinancieros.Persistencia.Excepciones;

namespace PrestamosFinancieros.Persistencia.Mapeadores;

/// <summary>Reconstruye Cliente a partir del JOIN explícito entre Clientes y Personas.</summary>
public static class MapeadorClienteDataReader
{
    public static Cliente Mapear(IDataRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);

        try
        {
            var persona = MapeadorPersonaDataReader.Mapear(record);

            return Cliente.Reconstruir(
                ClienteId.Crear(Texto(record, "ClienteID")),
                persona,
                Ingresos.Crear(Decimal(record, "ClienteIngresos")),
                EstadoCivilExtensions.DesdeCodigo(Caracter(record, "ClienteEstadoCivil")),
                EstadoFinancieroExtensions.DesdeCodigo(Caracter(record, "ClienteEstadoFinanciero")),
                CondicionLaboralExtensions.DesdeCodigo(Caracter(record, "ClienteCondicionLaboral")),
                TextoOpcional(record, "ClienteObservaciones"),
                EstadoClienteExtensions.DesdeCodigo(Caracter(record, "ClienteEstado")));
        }
        catch (Exception ex) when (ex is not ExcepcionPersistencia)
        {
            throw new ExcepcionPersistencia("Error al mapear el JOIN de Clientes y Personas.", ex);
        }
    }

    public static async Task<List<Cliente>> MapearListaAsync(DbDataReader reader, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(reader);
        var clientes = new List<Cliente>();
        while (await reader.ReadAsync(cancellationToken))
            clientes.Add(Mapear(reader));
        return clientes;
    }

    private static string Texto(IDataRecord record, string columna)
    {
        var ordinal = record.GetOrdinal(columna);
        if (record.IsDBNull(ordinal))
            throw new ExcepcionPersistencia($"La columna obligatoria '{columna}' llegó nula.");
        return Convert.ToString(record.GetValue(ordinal))!.Trim();
    }

    private static string? TextoOpcional(IDataRecord record, string columna)
    {
        var ordinal = record.GetOrdinal(columna);
        return record.IsDBNull(ordinal) ? null : Convert.ToString(record.GetValue(ordinal))?.Trim();
    }

    private static decimal Decimal(IDataRecord record, string columna) =>
        Convert.ToDecimal(record.GetValue(record.GetOrdinal(columna)));

    private static DateTime Fecha(IDataRecord record, string columna) =>
        Convert.ToDateTime(record.GetValue(record.GetOrdinal(columna)));

    private static char Caracter(IDataRecord record, string columna)
    {
        var valor = Texto(record, columna);
        if (valor.Length == 0)
            throw new ExcepcionPersistencia($"La columna '{columna}' no contiene un código válido.");
        return valor[0];
    }
}
