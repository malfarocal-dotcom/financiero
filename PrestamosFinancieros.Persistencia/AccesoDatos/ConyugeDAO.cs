using System.Data;
using Microsoft.Data.SqlClient;
using PrestamosFinancieros.Dominio.Entidades;
using PrestamosFinancieros.Dominio.ObjetosValor;
using PrestamosFinancieros.Dominio.Repositorios;
using PrestamosFinancieros.Persistencia.Conexion;
using PrestamosFinancieros.Persistencia.Constantes;
using PrestamosFinancieros.Persistencia.Excepciones;
using PrestamosFinancieros.Persistencia.Mapeadores;

namespace PrestamosFinancieros.Persistencia.AccesoDatos;

/// <summary>
/// Persiste el cónyuge y su persona como una unidad. Toda consulta se delega
/// a un procedimiento almacenado, sin sentencias SQL embebidas.
/// </summary>
public sealed class ConyugeDAO : IConyugeRepository
{
    private readonly IConexionSqlServer _conexion;

    public ConyugeDAO(IConexionSqlServer conexion) =>
        _conexion = conexion ?? throw new ArgumentNullException(nameof(conexion));

    public Task<Conyuge?> ObtenerPorIdAsync(ConyugeId id, CancellationToken cancellationToken = default) =>
        ConsultarUnoAsync(ProcedimientosCliente.Conyuges.ListarPorIdCompleto, "@ConyugueID",
            id.Valor, cancellationToken);

    public Task<Conyuge?> ObtenerPorClienteIdAsync(ClienteId clienteId,
        CancellationToken cancellationToken = default) =>
        ConsultarUnoAsync(ProcedimientosCliente.Conyuges.ListarPorClienteCompleto, "@ClienteID",
            clienteId.Valor, cancellationToken);

    /// <summary>Evita registrar más de un cónyuge para el mismo cliente.</summary>
    public async Task<bool> ExisteParaClienteAsync(ClienteId clienteId, ConyugeId? excluirId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            using var conexion = await _conexion.AbrirConexionAsync(cancellationToken);
            using var comando = CrearComando(ProcedimientosCliente.Conyuges.ExisteParaCliente, conexion);
            comando.Parameters.Add("@ClienteID", SqlDbType.NChar, 8).Value = clienteId.Valor;
            comando.Parameters.Add("@ConyugueIDExcluir", SqlDbType.NChar, 8).Value =
                (object?)excluirId?.Valor ?? DBNull.Value;
            return Convert.ToBoolean(await comando.ExecuteScalarAsync(cancellationToken));
        }
        catch (SqlException ex)
        {
            throw SqlError("validar el cónyuge del cliente", ex);
        }
    }

    /// <summary>Valida el documento y excluye al registro actual durante una edición.</summary>
    public async Task<bool> ExisteConNumeroDocumentoAsync(string numeroDocumento, ConyugeId? excluirId = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(numeroDocumento))
            return false;

        try
        {
            using var conexion = await _conexion.AbrirConexionAsync(cancellationToken);
            using var comando = CrearComando(ProcedimientosCliente.Conyuges.ExisteNumeroDocumento, conexion);
            comando.Parameters.Add("@NumeroDocumento", SqlDbType.NVarChar, 20).Value = numeroDocumento.Trim();
            comando.Parameters.Add("@ConyugueIDExcluir", SqlDbType.NChar, 8).Value =
                (object?)excluirId?.Valor ?? DBNull.Value;
            return Convert.ToBoolean(await comando.ExecuteScalarAsync(cancellationToken));
        }
        catch (SqlException ex)
        {
            throw SqlError("validar el documento del cónyuge", ex);
        }
    }

    public Task AgregarAsync(Conyuge conyuge, CancellationToken cancellationToken = default) =>
        GuardarTransaccionalAsync(ProcedimientosCliente.Personas.Guardar,
            ProcedimientosCliente.Conyuges.Guardar, conyuge, cancellationToken);

    public Task ActualizarAsync(Conyuge conyuge, CancellationToken cancellationToken = default) =>
        GuardarTransaccionalAsync(ProcedimientosCliente.Personas.Modificar,
            ProcedimientosCliente.Conyuges.Modificar, conyuge, cancellationToken);

    public async Task EliminarAsync(ConyugeId id, CancellationToken cancellationToken = default)
    {
        try
        {
            using var conexion = await _conexion.AbrirConexionAsync(cancellationToken);
            using var comando = CrearComando(ProcedimientosCliente.Conyuges.Eliminar, conexion);
            comando.Parameters.Add("@ConyugueID", SqlDbType.NChar, 8).Value = id.Valor;
            await comando.ExecuteNonQueryAsync(cancellationToken);
        }
        catch (SqlException ex)
        {
            throw SqlError("eliminar el cónyuge", ex);
        }
    }

    private async Task<Conyuge?> ConsultarUnoAsync(string procedimiento, string parametro, string id,
        CancellationToken cancellationToken)
    {
        try
        {
            using var conexion = await _conexion.AbrirConexionAsync(cancellationToken);
            using var comando = CrearComando(procedimiento, conexion);
            comando.Parameters.Add(parametro, SqlDbType.NChar, 8).Value = id;
            using var reader = await comando.ExecuteReaderAsync(cancellationToken);
            return await reader.ReadAsync(cancellationToken) ? MapeadorConyugeDataReader.Mapear(reader) : null;
        }
        catch (SqlException ex)
        {
            throw SqlError("consultar el cónyuge", ex);
        }
    }

    /// <summary>Ejecuta Persona y Conyugue en la misma transacción.</summary>
    private async Task GuardarTransaccionalAsync(string procedimientoPersona, string procedimientoConyuge,
        Conyuge conyuge, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(conyuge);
        using var conexion = await _conexion.AbrirConexionAsync(cancellationToken);
        using var transaccion = System.Transactions.Transaction.Current is null
            ? (SqlTransaction)await conexion.BeginTransactionAsync(cancellationToken) : null;
        try
        {
            using (var persona = CrearComando(procedimientoPersona, conexion, transaccion))
            {
                ParametrosPersonaSql.Agregar(persona, conyuge.Persona);
                await persona.ExecuteNonQueryAsync(cancellationToken);
            }

            using (var relacion = CrearComando(procedimientoConyuge, conexion, transaccion))
            {
                relacion.Parameters.Add("@ConyugueID", SqlDbType.NChar, 8).Value = conyuge.Id.Valor;
                relacion.Parameters.Add("@ConyugueClienteID", SqlDbType.NChar, 8).Value = conyuge.ClienteId.Valor;
                relacion.Parameters.Add("@ConyuguePersonaID", SqlDbType.NChar, 8).Value = conyuge.Persona.Id.Valor;
                await relacion.ExecuteNonQueryAsync(cancellationToken);
            }

            if (transaccion is not null) await transaccion.CommitAsync(cancellationToken);
        }
        catch (SqlException ex)
        {
            await RevertirAsync(transaccion, cancellationToken);
            throw SqlError("guardar el cónyuge y su persona", ex);
        }
        catch
        {
            await RevertirAsync(transaccion, cancellationToken);
            throw;
        }
    }

    private static SqlCommand CrearComando(string procedimiento, SqlConnection conexion,
        SqlTransaction? transaccion = null) => new(procedimiento, conexion, transaccion)
        {
            CommandType = CommandType.StoredProcedure
        };

    private static async Task RevertirAsync(SqlTransaction? transaccion, CancellationToken cancellationToken)
    {
        if (transaccion is null) return;
        try { await transaccion.RollbackAsync(cancellationToken); }
        catch { /* Se conserva la excepción original. */ }
    }

    private static ExcepcionPersistencia SqlError(string operacion, SqlException ex) =>
        new($"Error de SQL al {operacion}: {ex.Message}", ex.Number, ex);
}

