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
/// Persiste ReferenciasPersonales y Personas como una unidad transaccional.
/// Las búsquedas usan únicamente procedimientos almacenados.
/// </summary>
public sealed class ReferenciaPersonalDAO : IReferenciaPersonalRepository
{
    private readonly IConexionSqlServer _conexion;

    public ReferenciaPersonalDAO(IConexionSqlServer conexion) =>
        _conexion = conexion ?? throw new ArgumentNullException(nameof(conexion));

    public async Task<ReferenciaPersonal?> ObtenerPorIdAsync(ReferenciaPersonalId id,
        CancellationToken cancellationToken = default)
    {
        var lista = await ConsultarAsync(ProcedimientosCliente.ReferenciasPersonales.ListarPorIdCompleto,
            "@ReferenciaID", id.Valor, cancellationToken);
        return lista.FirstOrDefault();
    }

    public Task<IReadOnlyList<ReferenciaPersonal>> ListarPorClienteIdAsync(ClienteId clienteId,
        CancellationToken cancellationToken = default) =>
        ConsultarAsync(ProcedimientosCliente.ReferenciasPersonales.ListarPorClienteCompleto,
            "@ClienteID", clienteId.Valor, cancellationToken);

    /// <summary>Valida la unicidad del documento, excluyendo la referencia que se edita.</summary>
    public async Task<bool> ExisteConNumeroDocumentoAsync(string numeroDocumento,
        ReferenciaPersonalId? excluirId = null, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(numeroDocumento))
            return false;

        try
        {
            using var conexion = await _conexion.AbrirConexionAsync(cancellationToken);
            using var comando = CrearComando(
                ProcedimientosCliente.ReferenciasPersonales.ExisteNumeroDocumento, conexion);
            comando.Parameters.Add("@NumeroDocumento", SqlDbType.NVarChar, 20).Value = numeroDocumento.Trim();
            comando.Parameters.Add("@ReferenciaIDExcluir", SqlDbType.NChar, 8).Value =
                (object?)excluirId?.Valor ?? DBNull.Value;
            return Convert.ToBoolean(await comando.ExecuteScalarAsync(cancellationToken));
        }
        catch (SqlException ex)
        {
            throw SqlError("validar la referencia personal", ex);
        }
    }

    public Task AgregarAsync(ReferenciaPersonal referencia, CancellationToken cancellationToken = default) =>
        GuardarTransaccionalAsync(ProcedimientosCliente.Personas.Guardar,
            ProcedimientosCliente.ReferenciasPersonales.Guardar, referencia, cancellationToken);

    public Task ActualizarAsync(ReferenciaPersonal referencia, CancellationToken cancellationToken = default) =>
        GuardarTransaccionalAsync(ProcedimientosCliente.Personas.Modificar,
            ProcedimientosCliente.ReferenciasPersonales.Modificar, referencia, cancellationToken);

    public async Task EliminarAsync(ReferenciaPersonalId id, CancellationToken cancellationToken = default)
    {
        try
        {
            using var conexion = await _conexion.AbrirConexionAsync(cancellationToken);
            using var comando = CrearComando(ProcedimientosCliente.ReferenciasPersonales.Eliminar, conexion);
            comando.Parameters.Add("@ReferenciaID", SqlDbType.NChar, 8).Value = id.Valor;
            await comando.ExecuteNonQueryAsync(cancellationToken);
        }
        catch (SqlException ex)
        {
            throw SqlError("eliminar la referencia personal", ex);
        }
    }

    private async Task<IReadOnlyList<ReferenciaPersonal>> ConsultarAsync(string procedimiento,
        string parametro, string id, CancellationToken cancellationToken)
    {
        try
        {
            using var conexion = await _conexion.AbrirConexionAsync(cancellationToken);
            using var comando = CrearComando(procedimiento, conexion);
            comando.Parameters.Add(parametro, SqlDbType.NChar, 8).Value = id;
            using var reader = await comando.ExecuteReaderAsync(cancellationToken);
            return await MapeadorReferenciaPersonalDataReader.MapearListaAsync(reader, cancellationToken);
        }
        catch (SqlException ex)
        {
            throw SqlError("consultar referencias personales", ex);
        }
    }

    /// <summary>Guarda la persona y la relación de referencia dentro de una transacción.</summary>
    private async Task GuardarTransaccionalAsync(string procedimientoPersona, string procedimientoReferencia,
        ReferenciaPersonal referencia, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(referencia);
        using var conexion = await _conexion.AbrirConexionAsync(cancellationToken);
        using var transaccion = System.Transactions.Transaction.Current is null
            ? (SqlTransaction)await conexion.BeginTransactionAsync(cancellationToken) : null;
        try
        {
            using (var persona = CrearComando(procedimientoPersona, conexion, transaccion))
            {
                ParametrosPersonaSql.Agregar(persona, referencia.Persona);
                await persona.ExecuteNonQueryAsync(cancellationToken);
            }

            using (var relacion = CrearComando(procedimientoReferencia, conexion, transaccion))
            {
                relacion.Parameters.Add("@ReferenciaID", SqlDbType.NChar, 8).Value = referencia.Id.Valor;
                relacion.Parameters.Add("@ReferenciaClienteID", SqlDbType.NChar, 8).Value = referencia.ClienteId.Valor;
                relacion.Parameters.Add("@ReferenciaPersonaID", SqlDbType.NChar, 8).Value = referencia.Persona.Id.Valor;
                relacion.Parameters.Add("@ReferenciaParentesco", SqlDbType.NVarChar, 20).Value = referencia.Parentesco;
                relacion.Parameters.Add("@ReferenciaDescripcion", SqlDbType.NVarChar, 50).Value = referencia.Descripcion;
                await relacion.ExecuteNonQueryAsync(cancellationToken);
            }

            if (transaccion is not null) await transaccion.CommitAsync(cancellationToken);
        }
        catch (SqlException ex)
        {
            await RevertirAsync(transaccion, cancellationToken);
            throw SqlError("guardar la referencia y su persona", ex);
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

