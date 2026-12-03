using System.Data;
using Microsoft.Data.SqlClient;
using PrestamosFinancieros.Dominio.Entidades;
using PrestamosFinancieros.Dominio.Enums;
using PrestamosFinancieros.Dominio.Repositorios;
using PrestamosFinancieros.Dominio.ObjetosValor;
using PrestamosFinancieros.Persistencia.Conexion;
using PrestamosFinancieros.Persistencia.Constantes;
using PrestamosFinancieros.Persistencia.Excepciones;
using PrestamosFinancieros.Persistencia.Mapeadores;

namespace PrestamosFinancieros.Persistencia.AccesoDatos;

/// <summary>
/// Persiste el agregado Cliente sobre Personas y Clientes. Todas las lecturas y
/// escrituras se realizan mediante procedimientos almacenados parametrizados.
/// </summary>
public sealed class ClienteDAO : IClienteRepository
{
    private readonly IConexionSqlServer _conexionSqlServer;

    public ClienteDAO(IConexionSqlServer conexionSqlServer) =>
        _conexionSqlServer = conexionSqlServer ?? throw new ArgumentNullException(nameof(conexionSqlServer));

    /// <summary>Obtiene una página con los datos del cliente y de su persona.</summary>
    private async Task<IEnumerable<Cliente>> ConsultarTodosAsync(int pagina = 1, int registrosPorPagina = 20,
        CancellationToken cancellationToken = default)
    {
        ValidarPaginacion(pagina, registrosPorPagina);
        try
        {
            using var conexion = await _conexionSqlServer.AbrirConexionAsync(cancellationToken);
            using var comando = CrearComando(ProcedimientosCliente.ListarCompleto, conexion);
            comando.Parameters.Add("@Pagina", SqlDbType.Int).Value = pagina;
            comando.Parameters.Add("@RegistrosPorPagina", SqlDbType.Int).Value = registrosPorPagina;
            using var reader = await comando.ExecuteReaderAsync(cancellationToken);
            return await MapeadorClienteDataReader.MapearListaAsync(reader, cancellationToken);
        }
        catch (SqlException ex)
        {
            throw SqlError("consultar el listado de clientes", ex);
        }
    }

    private async Task<Cliente?> ConsultarPorIdAsync(string clienteId, CancellationToken cancellationToken = default)
    {
        ValidarId(clienteId, nameof(clienteId));
        return await ConsultarUnoAsync(ProcedimientosCliente.ListarPorIdCompleto, "@ClienteID",
            clienteId.Trim(), SqlDbType.NChar, 8, cancellationToken);
    }

    private async Task<Cliente?> ConsultarPorDocumentoAsync(string numeroDocumento,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(numeroDocumento))
            throw new ArgumentException("El número de documento es obligatorio.", nameof(numeroDocumento));

        return await ConsultarUnoAsync(ProcedimientosCliente.ListarPorDocumentoCompleto, "@NumeroDocumento",
            numeroDocumento.Trim(), SqlDbType.NVarChar, 20, cancellationToken);
    }

    /// <summary>Guarda Persona y Cliente dentro de la misma transacción local.</summary>
    private async Task<bool> GuardarAsync(Cliente cliente, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(cliente);
        using var conexion = await _conexionSqlServer.AbrirConexionAsync(cancellationToken);
        using var transaccion = System.Transactions.Transaction.Current is null
            ? (SqlTransaction)await conexion.BeginTransactionAsync(cancellationToken) : null;
        try
        {
            await EjecutarPersonaAsync(ProcedimientosCliente.Personas.Guardar, cliente.Persona, conexion, transaccion, cancellationToken);
            await EjecutarClienteAsync(ProcedimientosCliente.Guardar, cliente, conexion, transaccion, cancellationToken);
            if (transaccion is not null) await transaccion.CommitAsync(cancellationToken);
            return true;
        }
        catch (SqlException ex)
        {
            await RevertirSilenciosamenteAsync(transaccion, cancellationToken);
            throw SqlError("guardar el cliente y su persona", ex);
        }
        catch
        {
            await RevertirSilenciosamenteAsync(transaccion, cancellationToken);
            throw;
        }
    }

    /// <summary>Actualiza Persona y Cliente de forma atómica.</summary>
    private async Task<bool> ModificarAsync(Cliente cliente, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(cliente);
        using var conexion = await _conexionSqlServer.AbrirConexionAsync(cancellationToken);
        using var transaccion = System.Transactions.Transaction.Current is null
            ? (SqlTransaction)await conexion.BeginTransactionAsync(cancellationToken) : null;
        try
        {
            await EjecutarPersonaAsync(ProcedimientosCliente.Personas.Modificar, cliente.Persona, conexion, transaccion, cancellationToken);
            await EjecutarClienteAsync(ProcedimientosCliente.Modificar, cliente, conexion, transaccion, cancellationToken);
            if (transaccion is not null) await transaccion.CommitAsync(cancellationToken);
            return true;
        }
        catch (SqlException ex)
        {
            await RevertirSilenciosamenteAsync(transaccion, cancellationToken);
            throw SqlError("modificar el cliente y su persona", ex);
        }
        catch
        {
            await RevertirSilenciosamenteAsync(transaccion, cancellationToken);
            throw;
        }
    }

    private async Task<bool> EliminarAsync(string clienteId, CancellationToken cancellationToken = default)
    {
        ValidarId(clienteId, nameof(clienteId));
        try
        {
            using var conexion = await _conexionSqlServer.AbrirConexionAsync(cancellationToken);
            using var comando = CrearComando(ProcedimientosCliente.Eliminar, conexion);
            comando.Parameters.Add("@ClienteID", SqlDbType.NChar, 8).Value = clienteId.Trim();
            await comando.ExecuteNonQueryAsync(cancellationToken);
            return true;
        }
        catch (SqlException ex)
        {
            throw SqlError($"desactivar el cliente '{clienteId}'", ex);
        }
    }

    public Task<Cliente?> ObtenerPorIdAsync(ClienteId id, CancellationToken cancellationToken = default) =>
        ConsultarPorIdAsync(id.Valor, cancellationToken);

    public Task<Cliente?> ObtenerPorNumeroDocumentoAsync(string numeroDocumento,
        CancellationToken cancellationToken = default) => ConsultarPorDocumentoAsync(numeroDocumento, cancellationToken);

    /// <summary>Valida la unicidad del documento sin incluir al cliente que se edita.</summary>
    public async Task<bool> ExisteConNumeroDocumentoAsync(string numeroDocumento, ClienteId? excluirId = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(numeroDocumento))
            return false;

        try
        {
            using var conexion = await _conexionSqlServer.AbrirConexionAsync(cancellationToken);
            using var comando = CrearComando(ProcedimientosCliente.ExisteNumeroDocumento, conexion);
            comando.Parameters.Add("@NumeroDocumento", SqlDbType.NVarChar, 20).Value = numeroDocumento.Trim();
            comando.Parameters.Add("@ClienteIDExcluir", SqlDbType.NChar, 8).Value =
                (object?)excluirId?.Valor ?? DBNull.Value;
            return Convert.ToBoolean(await comando.ExecuteScalarAsync(cancellationToken));
        }
        catch (SqlException ex)
        {
            throw SqlError("validar la unicidad del documento", ex);
        }
    }

    /// <summary>Consulta si el cliente conserva préstamos activos, morosos o incumplidos.</summary>
    public async Task<bool> TienePrestamosNoCanceladosAsync(ClienteId id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            using var conexion = await _conexionSqlServer.AbrirConexionAsync(cancellationToken);
            using var comando = CrearComando(ProcedimientosCliente.TienePrestamosNoCancelados, conexion);
            comando.Parameters.Add("@ClienteID", SqlDbType.NChar, 8).Value = id.Valor;
            return Convert.ToBoolean(await comando.ExecuteScalarAsync(cancellationToken));
        }
        catch (SqlException ex)
        {
            throw SqlError("validar préstamos no cancelados del cliente", ex);
        }
    }

    public async Task<IReadOnlyList<Cliente>> ListarAsync(int pagina = 1, int registrosPorPagina = 20,
        CancellationToken cancellationToken = default) =>
        (await ConsultarTodosAsync(pagina, registrosPorPagina, cancellationToken)).ToList();

    public async Task<bool> TieneSolicitudesEnEvaluacionAsync(ClienteId id, CancellationToken cancellationToken = default)
    {
        try
        {
            using var conexion = await _conexionSqlServer.AbrirConexionAsync(cancellationToken);
            using var comando = CrearComando(ProcedimientosCliente.TieneSolicitudesEnEvaluacion, conexion);
            comando.Parameters.Add("@ClienteID", SqlDbType.NChar, 8).Value = id.Valor;
            return Convert.ToBoolean(await comando.ExecuteScalarAsync(cancellationToken));
        }
        catch (SqlException ex) { throw SqlError("validar solicitudes en evaluación del cliente", ex); }
    }

    public async Task AgregarAsync(Cliente cliente, CancellationToken cancellationToken = default) =>
        _ = await GuardarAsync(cliente, cancellationToken);

    public async Task ActualizarAsync(Cliente cliente, CancellationToken cancellationToken = default) =>
        _ = await ModificarAsync(cliente, cancellationToken);

    public async Task DesactivarAsync(ClienteId id, CancellationToken cancellationToken = default) =>
        _ = await EliminarAsync(id.Valor, cancellationToken);

    private async Task<Cliente?> ConsultarUnoAsync(string procedimiento, string parametro, string valor,
        SqlDbType tipo, int longitud, CancellationToken cancellationToken)
    {
        try
        {
            using var conexion = await _conexionSqlServer.AbrirConexionAsync(cancellationToken);
            using var comando = CrearComando(procedimiento, conexion);
            comando.Parameters.Add(parametro, tipo, longitud).Value = valor;
            using var reader = await comando.ExecuteReaderAsync(cancellationToken);
            return await reader.ReadAsync(cancellationToken) ? MapeadorClienteDataReader.Mapear(reader) : null;
        }
        catch (SqlException ex)
        {
            throw SqlError("consultar el cliente", ex);
        }
    }

    private static async Task EjecutarPersonaAsync(string procedimiento, Persona persona,
        SqlConnection conexion, SqlTransaction? transaccion, CancellationToken cancellationToken)
    {
        using var comando = CrearComando(procedimiento, conexion, transaccion);
        ParametrosPersonaSql.Agregar(comando, persona);
        await comando.ExecuteNonQueryAsync(cancellationToken);
    }

    private static async Task EjecutarClienteAsync(string procedimiento, Cliente cliente,
        SqlConnection conexion, SqlTransaction? transaccion, CancellationToken cancellationToken)
    {
        using var comando = CrearComando(procedimiento, conexion, transaccion);
        comando.Parameters.Add("@ClienteID", SqlDbType.NChar, 8).Value = cliente.Id.Valor;
        comando.Parameters.Add("@ClientePersonaID", SqlDbType.NChar, 8).Value = cliente.Persona.Id.Valor;
        var ingresos = comando.Parameters.Add("@ClienteIngresos", SqlDbType.Decimal);
        ingresos.Precision = 10;
        ingresos.Scale = 2;
        ingresos.Value = cliente.Ingresos.Valor;
        comando.Parameters.Add("@ClienteEstadoCivil", SqlDbType.NChar, 1).Value = cliente.EstadoCivil.ACodigo();
        comando.Parameters.Add("@ClienteEstadoFinanciero", SqlDbType.NChar, 1).Value = cliente.EstadoFinanciero.ACodigo();
        comando.Parameters.Add("@ClienteCondicionLaboral", SqlDbType.NChar, 1).Value = cliente.CondicionLaboral.ACodigo();
        comando.Parameters.Add("@ClienteObservaciones", SqlDbType.NVarChar, 200).Value =
            (object?)cliente.Observaciones ?? DBNull.Value;
        await comando.ExecuteNonQueryAsync(cancellationToken);
    }

    private static SqlCommand CrearComando(string procedimiento, SqlConnection conexion,
        SqlTransaction? transaccion = null) => new(procedimiento, conexion, transaccion)
        {
            CommandType = CommandType.StoredProcedure
        };

    private static void ValidarId(string? id, string parametro)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("El identificador es obligatorio.", parametro);
    }

    private static void ValidarPaginacion(int pagina, int cantidad)
    {
        if (pagina < 1 || cantidad is < 1 or > 100)
            throw new ArgumentOutOfRangeException(nameof(pagina),
                "La página debe ser positiva y la cantidad debe estar entre 1 y 100.");
    }

    private static ExcepcionPersistencia SqlError(string operacion, SqlException ex) =>
        new($"Error de SQL al {operacion}: {ex.Message}", ex.Number, ex);

    private static async Task RevertirSilenciosamenteAsync(SqlTransaction? transaccion,
        CancellationToken cancellationToken)
    {
        if (transaccion is null) return;
        try { await transaccion.RollbackAsync(cancellationToken); }
        catch { /* Se conserva la excepción original. */ }
    }
}
