using System.Data;
using Microsoft.Data.SqlClient;
using PrestamosFinancieros.Dominio.Entidades;
using PrestamosFinancieros.Dominio.Repositorios;
using PrestamosFinancieros.Persistencia.Conexion;

namespace PrestamosFinancieros.Persistencia.AccesoDatos;

public sealed class UsuarioDAO(IConexionSqlServer conexion) : IUsuarioRepository
{
    public Task<UsuarioAcceso?> ObtenerPorNombreAsync(string nombre, CancellationToken cancellationToken = default) =>
        ConsultarAsync("@UsuarioNombre", nombre, SqlDbType.NVarChar, 100, cancellationToken);

    public Task<UsuarioAcceso?> ObtenerPorIdAsync(string id, CancellationToken cancellationToken = default) =>
        ConsultarAsync("@UsuarioID", id, SqlDbType.NChar, 8, cancellationToken);

    private async Task<UsuarioAcceso?> ConsultarAsync(string parametro, string valor, SqlDbType tipo,
        int longitud, CancellationToken cancellationToken)
    {
        using var db = await conexion.AbrirConexionAsync(cancellationToken);
        using var comando = new SqlCommand("spUsuariosObtenerParaAcceso", db) { CommandType = CommandType.StoredProcedure };
        comando.Parameters.Add(parametro, tipo, longitud).Value = valor;
        using var reader = await comando.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken)) return null;
        var usuario = new UsuarioAcceso(reader["UsuarioID"].ToString()!.Trim(),
            reader["UsuarioNombre"].ToString()!.Trim(), reader["UsuarioContrasenia"].ToString()!,
            reader["RolUsuarioDescripcion"].ToString()!.Trim());
        // El esquema original no tiene unicidad de nombre de usuario. Un nombre ambiguo no autentica.
        return await reader.ReadAsync(cancellationToken) ? null : usuario;
    }
}
