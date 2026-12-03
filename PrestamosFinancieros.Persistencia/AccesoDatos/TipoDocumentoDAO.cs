using System.Data;
using Microsoft.Data.SqlClient;
using PrestamosFinancieros.Dominio.Entidades;
using PrestamosFinancieros.Dominio.Repositorios;
using PrestamosFinancieros.Persistencia.Conexion;

namespace PrestamosFinancieros.Persistencia.AccesoDatos;

public sealed class TipoDocumentoDAO(IConexionSqlServer conexion) : ITipoDocumentoRepository
{
    public async Task<IReadOnlyList<TipoDocumento>> ListarActivosAsync(CancellationToken cancellationToken = default)
    {
        using var db = await conexion.AbrirConexionAsync(cancellationToken);
        using var comando = new SqlCommand("spTiposDocumentosListar", db) { CommandType = CommandType.StoredProcedure };
        comando.Parameters.Add("@RegistrosPorPagina", SqlDbType.Int).Value = 100;
        var parametroPagina = comando.Parameters.Add("@Pagina", SqlDbType.Int);
        var tipos = new List<TipoDocumento>();
        for (var pagina = 1; ; pagina++)
        {
            parametroPagina.Value = pagina;
            using var reader = await comando.ExecuteReaderAsync(cancellationToken);
            var cantidad = 0;
            while (await reader.ReadAsync(cancellationToken))
            {
                cantidad++;
                if (reader["TipoDocumentoEstado"].ToString()?.Trim() == "A")
                    tipos.Add(new TipoDocumento(reader["TipoDocumentoID"].ToString()!.Trim(),
                        reader["TipoDocumentoDescripcion"].ToString()!.Trim(),
                        reader["TipoDocumentoLongitud"].ToString()!.Trim()));
            }
            if (cantidad < 100) break;
        }
        return tipos.Where(t => t.EsAdmitido).ToList();
    }
}
