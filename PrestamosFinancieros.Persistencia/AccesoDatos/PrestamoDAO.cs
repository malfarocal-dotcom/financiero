using System.Data;
using Microsoft.Data.SqlClient;
using PrestamosFinancieros.Dominio.Entidades;
using PrestamosFinancieros.Dominio.Repositorios;
using PrestamosFinancieros.Dominio.Enums;
using PrestamosFinancieros.Dominio.ObjetosValor;
using PrestamosFinancieros.Persistencia.Conexion;
using PrestamosFinancieros.Persistencia.Constantes;
using PrestamosFinancieros.Persistencia.Excepciones;

namespace PrestamosFinancieros.Persistencia.AccesoDatos;

/// <summary>DAO de préstamos; todos los accesos se ejecutan mediante SP parametrizados.</summary>
public sealed class PrestamoDAO : IPrestamoRepository
{
    private readonly IConexionSqlServer _conexionSqlServer;

    public PrestamoDAO(IConexionSqlServer conexionSqlServer) =>
        _conexionSqlServer = conexionSqlServer ?? throw new ArgumentNullException(nameof(conexionSqlServer));

    public async Task<Prestamo?> ObtenerPorIdAsync(PrestamoId id, CancellationToken ct = default)
    {
        using var db = await _conexionSqlServer.AbrirConexionAsync(ct);
        using var comando = new SqlCommand("spPrestamosObtenerParaCronograma", db) { CommandType = CommandType.StoredProcedure };
        comando.Parameters.Add("@PrestamoID", SqlDbType.NChar, 8).Value = id.Valor;
        using var r = await comando.ExecuteReaderAsync(ct);
        if (!await r.ReadAsync(ct)) return null;
        string Texto(string nombre) => Convert.ToString(r[nombre])?.Trim() ?? "";
        return Prestamo.Reconstruir(id, Texto("PrestamoEmpleadoID"), ClienteId.Crear(Texto("PrestamoClienteID")),
            Texto("PrestamoTipoPrestamoID"), (decimal)r["PrestamoMontoSolicitado"], (int)r["PrestamoPlazoCuotas"],
            (decimal)r["PrestamoTEA"], Texto("PrestamoModalidadPago"), DateOnly.FromDateTime((DateTime)r["PrestamoFechaDesembolso"]),
            Texto("PrestamoMoneda"), Texto("PrestamoDestino"), Texto("PrestamoGarantia"),
            EstadoPrestamoExtensions.DesdeCodigo(Texto("PrestamoEstado")[0]), (DateTime)r["PrestamoFechaRegistro"], Texto("PrestamoObservaciones"));
    }

    public async Task<IReadOnlyList<OpcionCatalogo>> BuscarParaCronogramaAsync(string? buscar, CancellationToken ct = default)
    {
        using var db = await _conexionSqlServer.AbrirConexionAsync(ct);
        using var comando = new SqlCommand("spPrestamosBuscarParaCronograma", db) { CommandType = CommandType.StoredProcedure };
        comando.Parameters.Add("@Buscar", SqlDbType.NVarChar, 100).Value = buscar?.Trim() ?? "";
        using var r = await comando.ExecuteReaderAsync(ct);
        var resultado = new List<OpcionCatalogo>();
        while (await r.ReadAsync(ct)) resultado.Add(new(r.GetString(0).Trim(), r.GetString(1).Trim()));
        return resultado;
    }

    public async Task<bool> ClienteTieneMoraOIncumplimientoAsync(ClienteId clienteId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            using var conexion = await _conexionSqlServer.AbrirConexionAsync(cancellationToken);
            using var comando = new SqlCommand(ProcedimientosPrestamo.ClienteTieneMoraOIncumplimiento, conexion)
            {
                CommandType = CommandType.StoredProcedure
            };
            comando.Parameters.Add("@ClienteID", SqlDbType.NChar, 8).Value = clienteId.Valor;
            return Convert.ToBoolean(await comando.ExecuteScalarAsync(cancellationToken));
        }
        catch (SqlException ex)
        {
            throw SqlError("validar morosidad del cliente", ex);
        }
    }

    public async Task AgregarAsync(Prestamo prestamo, CancellationToken cancellationToken = default) =>
        _ = await EjecutarEscrituraAsync(ProcedimientosPrestamo.Guardar, prestamo, cancellationToken);

    private async Task<bool> EjecutarEscrituraAsync(string procedimiento, Prestamo prestamo, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(prestamo);
        try
        {
            using var conexion = await _conexionSqlServer.AbrirConexionAsync(cancellationToken);
            using var comando = new SqlCommand(procedimiento, conexion) { CommandType = CommandType.StoredProcedure };
            AgregarParametros(comando, prestamo);
            await comando.ExecuteNonQueryAsync(cancellationToken);
            return true;
        }
        catch (SqlException ex)
        {
            throw SqlError($"ejecutar {procedimiento}", ex);
        }
    }

    private static void AgregarParametros(SqlCommand comando, Prestamo prestamo)
    {
        comando.Parameters.Add("@PrestamoID", SqlDbType.NChar, 8).Value = prestamo.Id.Valor;
        comando.Parameters.Add("@PrestamoEmpleadoID", SqlDbType.NChar, 8).Value = prestamo.EmpleadoId;
        comando.Parameters.Add("@PrestamoClienteID", SqlDbType.NChar, 8).Value = prestamo.ClienteId.Valor;
        comando.Parameters.Add("@PrestamoTipoPrestamoID", SqlDbType.NChar, 8).Value = prestamo.TipoPrestamoId;
        var monto = comando.Parameters.Add("@PrestamoMontoSolicitado", SqlDbType.Decimal);
        monto.Precision = 12; monto.Scale = 2; monto.Value = prestamo.MontoSolicitado;
        comando.Parameters.Add("@PrestamoPlazoCuotas", SqlDbType.Int).Value = prestamo.PlazoCuotas;
        var tea = comando.Parameters.Add("@PrestamoTEA", SqlDbType.Decimal);
        tea.Precision = 10; tea.Scale = 8; tea.Value = prestamo.Tea;
        comando.Parameters.Add("@PrestamoModalidadPago", SqlDbType.NChar, 8).Value = prestamo.ModalidadPagoId;
        comando.Parameters.Add("@PrestamoFechaDesembolso", SqlDbType.Date).Value = prestamo.FechaDesembolso.ToDateTime(TimeOnly.MinValue);
        comando.Parameters.Add("@PrestamoMoneda", SqlDbType.NChar, 8).Value = prestamo.MonedaId;
        comando.Parameters.Add("@PrestamoDestino", SqlDbType.NVarChar, 50).Value = (object?)prestamo.Destino ?? DBNull.Value;
        comando.Parameters.Add("@PrestamoObservaciones", SqlDbType.NVarChar, 200).Value = (object?)prestamo.Observaciones ?? DBNull.Value;
        comando.Parameters.Add("@PrestamoGarantia", SqlDbType.NVarChar, 50).Value = (object?)prestamo.Garantia ?? DBNull.Value;
    }

    private static ExcepcionPersistencia SqlError(string operacion, SqlException ex) =>
        new($"Error de SQL al {operacion}: {ex.Message}", ex.Number, ex);
}
