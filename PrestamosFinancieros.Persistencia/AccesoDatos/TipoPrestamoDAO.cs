using System.Data;
using Microsoft.Data.SqlClient;
using PrestamosFinancieros.Dominio.Entidades;
using PrestamosFinancieros.Dominio.Repositorios;
using PrestamosFinancieros.Persistencia.Conexion;
using PrestamosFinancieros.Persistencia.Constantes;
using PrestamosFinancieros.Persistencia.Excepciones;

namespace PrestamosFinancieros.Persistencia.AccesoDatos;

/// <summary>Consulta la política de un tipo de préstamo mediante su SP de listado por ID.</summary>
public sealed class TipoPrestamoDAO : ITipoPrestamoRepository
{
    private readonly IConexionSqlServer _conexion;

    public TipoPrestamoDAO(IConexionSqlServer conexion) =>
        _conexion = conexion ?? throw new ArgumentNullException(nameof(conexion));

    public async Task<TipoPrestamo?> ObtenerPorIdAsync(string tipoPrestamoId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(tipoPrestamoId))
            throw new ArgumentException("El tipo de préstamo es obligatorio.", nameof(tipoPrestamoId));

        try
        {
            using var conexion = await _conexion.AbrirConexionAsync(cancellationToken);
            using var comando = new SqlCommand(ProcedimientosPrestamo.TiposPrestamos.ListarPorId, conexion)
            {
                CommandType = CommandType.StoredProcedure
            };
            comando.Parameters.Add("@TipoPrestamoID", SqlDbType.NChar, 8).Value = tipoPrestamoId.Trim();
            using var reader = await comando.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken))
                return null;

            return Mapear(reader);
        }
        catch (SqlException ex)
        {
            throw new ExcepcionPersistencia($"Error al consultar el tipo de préstamo: {ex.Message}", ex.Number, ex);
        }
    }

    internal static TipoPrestamo Mapear(IDataRecord reader) => new(
                reader.GetString(reader.GetOrdinal("TipoPrestamoID")).Trim(),
                reader.GetString(reader.GetOrdinal("TipoPrestamoDescripcion")).Trim(),
                reader.GetDecimal(reader.GetOrdinal("TipoPrestamoMontoMinimo")),
                reader.GetDecimal(reader.GetOrdinal("TipoPrestamoMontoMaximo")),
                reader.GetDecimal(reader.GetOrdinal("TipoPrestamoPlazoMinimo")),
                reader.GetDecimal(reader.GetOrdinal("TipoPrestamoPlazoMaximo")),
                reader.GetDecimal(reader.GetOrdinal("TipoPrestamoTEAMinima")),
                reader.GetDecimal(reader.GetOrdinal("TipoPrestamoTEAMaxima")),
                reader.GetString(reader.GetOrdinal("TipoPrestamoEstado")).Trim() == "A");
}
