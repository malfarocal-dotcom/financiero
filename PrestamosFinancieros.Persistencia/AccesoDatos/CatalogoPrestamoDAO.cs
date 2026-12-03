using System.Data;
using Microsoft.Data.SqlClient;
using PrestamosFinancieros.Dominio.Repositorios;
using PrestamosFinancieros.Persistencia.Conexion;
using PrestamosFinancieros.Persistencia.Constantes;
using PrestamosFinancieros.Persistencia.Excepciones;

namespace PrestamosFinancieros.Persistencia.AccesoDatos;

/// <summary>
/// Comprueba que empleado, modalidad y moneda existan y estén activos usando
/// los procedimientos de consulta por identificador de cada catálogo.
/// </summary>
public sealed class CatalogoPrestamoDAO : ICatalogoPrestamoRepository
{
    private readonly IConexionSqlServer _conexion;

    public CatalogoPrestamoDAO(IConexionSqlServer conexion) =>
        _conexion = conexion ?? throw new ArgumentNullException(nameof(conexion));

    public Task<bool> EmpleadoEstaActivoAsync(string empleadoId, CancellationToken cancellationToken = default) =>
        EstaActivoAsync(ProcedimientosPrestamo.Catalogos.EmpleadoListarPorId, "@EmpleadoID",
            "EmpleadoEstado", empleadoId, "empleado", cancellationToken);

    public Task<bool> ModalidadPagoEstaActivaAsync(string modalidadPagoId,
        CancellationToken cancellationToken = default) =>
        EstaActivoAsync(ProcedimientosPrestamo.Catalogos.ModalidadPagoListarPorId, "@ModalidadPagoID",
            "ModalidadPagoEstado", modalidadPagoId, "modalidad de pago", cancellationToken);

    public Task<bool> MonedaEstaActivaAsync(string monedaId, CancellationToken cancellationToken = default) =>
        EstaActivoAsync(ProcedimientosPrestamo.Catalogos.MonedaListarPorId, "@MonedaID",
            "MonedaEstado", monedaId, "moneda", cancellationToken);

    private async Task<bool> EstaActivoAsync(string procedimiento, string parametroId, string columnaEstado,
        string id, string catalogo, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(id))
            return false;

        try
        {
            using var conexion = await _conexion.AbrirConexionAsync(cancellationToken);
            using var comando = new SqlCommand(procedimiento, conexion)
            {
                CommandType = CommandType.StoredProcedure
            };
            comando.Parameters.Add(parametroId, SqlDbType.NChar, 8).Value = id.Trim();

            using var reader = await comando.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken))
                return false;

            var estado = Convert.ToString(reader.GetValue(reader.GetOrdinal(columnaEstado)))?.Trim();
            return string.Equals(estado, "A", StringComparison.OrdinalIgnoreCase);
        }
        catch (SqlException ex)
        {
            throw new ExcepcionPersistencia(
                $"Error al validar el catálogo de {catalogo}: {ex.Message}", ex.Number, ex);
        }
    }
}

