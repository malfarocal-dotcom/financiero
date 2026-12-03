using System.Data;
using Microsoft.Data.SqlClient;
using PrestamosFinancieros.Dominio.Repositorios;
using PrestamosFinancieros.Persistencia.Conexion;
using PrestamosFinancieros.Persistencia.Constantes;
using PrestamosFinancieros.Persistencia.Excepciones;

namespace PrestamosFinancieros.Persistencia.AccesoDatos;

/// <summary>
/// Obtiene el siguiente sufijo numérico por medio del SP de correlativos.
/// El DAO no conoce tablas ni contiene consultas SQL abiertas.
/// </summary>
public sealed class SecuenciaCorrelativaSqlServer : ISecuenciaCorrelativa
{
    private static readonly HashSet<string> PrefijosPermitidos =
        new(StringComparer.OrdinalIgnoreCase) { "PER", "CLI", "PRE", "CRO", "DCR", "CON", "REF" };

    private readonly IConexionSqlServer _conexion;

    public SecuenciaCorrelativaSqlServer(IConexionSqlServer conexion) =>
        _conexion = conexion ?? throw new ArgumentNullException(nameof(conexion));

    public async Task<int> ObtenerSiguienteAsync(string prefijoEntidad,
        CancellationToken cancellationToken = default)
    {
        var prefijo = prefijoEntidad?.Trim().ToUpperInvariant();
        if (prefijo is null || !PrefijosPermitidos.Contains(prefijo))
            throw new ArgumentException(
                $"No existe un correlativo configurado para '{prefijoEntidad}'.", nameof(prefijoEntidad));

        try
        {
            using var conexion = await _conexion.AbrirConexionAsync(cancellationToken);
            using var comando = new SqlCommand(ProcedimientosSoporte.ObtenerSiguienteCorrelativo, conexion)
            {
                CommandType = CommandType.StoredProcedure
            };
            comando.Parameters.Add("@Prefijo", SqlDbType.NChar, 3).Value = prefijo;

            var siguiente = Convert.ToInt32(await comando.ExecuteScalarAsync(cancellationToken)) + 1;
            if (siguiente is < 1 or > 99999)
                throw new ExcepcionPersistencia(
                    $"El SP devolvió un correlativo fuera de rango para el prefijo {prefijo}.");

            return siguiente;
        }
        catch (SqlException ex)
        {
            throw new ExcepcionPersistencia(
                $"Error al obtener el correlativo {prefijo}: {ex.Message}", ex.Number, ex);
        }
    }
}

