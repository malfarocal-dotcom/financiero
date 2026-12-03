using System.Data;
using Microsoft.Data.SqlClient;
using PrestamosFinancieros.Dominio.Entidades;
using PrestamosFinancieros.Dominio.Repositorios;
using PrestamosFinancieros.Persistencia.Conexion;

namespace PrestamosFinancieros.Persistencia.AccesoDatos;

public sealed class CatalogosRegistroPrestamoDAO(IConexionSqlServer conexion) : ICatalogosRegistroPrestamoRepository
{
    public Task<IReadOnlyList<OpcionCatalogo>> BuscarClientesActivosAsync(string? buscar, CancellationToken ct = default) =>
        ConsultarAsync("spClientesBuscarParaPrestamo", "@Buscar", buscar?.Trim() ?? "", ct);
    public async Task<IReadOnlyList<TipoPrestamo>> ListarTiposAsync(CancellationToken ct = default)
    {
        using var db = await conexion.AbrirConexionAsync(ct);
        using var comando = new SqlCommand("spTiposPrestamosOpciones", db) { CommandType = CommandType.StoredProcedure };
        using var reader = await comando.ExecuteReaderAsync(ct);
        var tipos = new List<TipoPrestamo>();
        while (await reader.ReadAsync(ct)) tipos.Add(TipoPrestamoDAO.Mapear(reader));
        return tipos;
    }
    public Task<IReadOnlyList<OpcionCatalogo>> ListarModalidadesAsync(CancellationToken ct = default) => ConsultarAsync("spModalidadesPagoOpciones", null, null, ct);
    public Task<IReadOnlyList<OpcionCatalogo>> ListarMonedasAsync(CancellationToken ct = default) => ConsultarAsync("spMonedasOpciones", null, null, ct);

    public async Task<string?> ObtenerEmpleadoPorUsuarioAsync(string usuarioId, CancellationToken ct = default)
    {
        using var db = await conexion.AbrirConexionAsync(ct);
        using var comando = new SqlCommand("spEmpleadosListarPorUsuario", db) { CommandType = CommandType.StoredProcedure };
        comando.Parameters.Add("@UsuarioID", SqlDbType.NChar, 8).Value = usuarioId;
        using var reader = await comando.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct)) return null;
        var id = reader.GetString(0).Trim();
        // Una asociación ambigua requiere corregir el catálogo antes de registrar créditos.
        return await reader.ReadAsync(ct) ? null : id;
    }

    private async Task<IReadOnlyList<OpcionCatalogo>> ConsultarAsync(string sp, string? parametro, string? valor, CancellationToken ct)
    {
        using var db = await conexion.AbrirConexionAsync(ct);
        using var comando = new SqlCommand(sp, db) { CommandType = CommandType.StoredProcedure };
        if (parametro is not null) comando.Parameters.Add(parametro, SqlDbType.NVarChar, 100).Value = valor;
        using var reader = await comando.ExecuteReaderAsync(ct);
        var opciones = new List<OpcionCatalogo>();
        while (await reader.ReadAsync(ct)) opciones.Add(new(reader.GetString(0).Trim(), reader.GetString(1).Trim()));
        return opciones;
    }
}
