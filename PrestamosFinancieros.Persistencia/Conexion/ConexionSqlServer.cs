using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using PrestamosFinancieros.Persistencia.Excepciones;

namespace PrestamosFinancieros.Persistencia.Conexion;

/// <summary>
/// Contrato para la creación y administración de conexiones con SQL Server.
/// </summary>
public interface IConexionSqlServer
{
    SqlConnection CrearConexion();
    Task<SqlConnection> AbrirConexionAsync(CancellationToken cancellationToken = default);
    string ObtenerCadenaConexion();
}

/// <summary>
/// Implementación de administración de conexiones a SQL Server para la base de datos financiera.
/// </summary>
public class ConexionSqlServer : IConexionSqlServer
{
    private readonly string _cadenaConexion;
    public const string ClaveConfiguracionPredeterminada = "ConexionSqlServer";

    public ConexionSqlServer(IConfiguration configuration)
    {
        if (configuration == null)
            throw new ArgumentNullException(nameof(configuration));

        _cadenaConexion = configuration.GetConnectionString(ClaveConfiguracionPredeterminada)
            ?? configuration.GetConnectionString("BDFinanciera")
            ?? configuration.GetConnectionString("DefaultConnection")
            ?? configuration.GetConnectionString("PrestamosFinancierosDB")
            ?? throw new ExcepcionPersistencia($"No se encontró una cadena de conexión válida ('{ClaveConfiguracionPredeterminada}', 'BDFinanciera' o 'DefaultConnection') en la configuración.");
    }

    public ConexionSqlServer(string cadenaConexion)
    {
        if (string.IsNullOrWhiteSpace(cadenaConexion))
            throw new ArgumentException("La cadena de conexión no puede ser nula ni vacía.", nameof(cadenaConexion));

        _cadenaConexion = cadenaConexion;
    }

    public string ObtenerCadenaConexion() => _cadenaConexion;

    public SqlConnection CrearConexion()
    {
        try
        {
            return new SqlConnection(_cadenaConexion);
        }
        catch (Exception ex)
        {
            throw new ExcepcionPersistencia("Error al instanciar la conexión a SQL Server.", ex);
        }
    }

    public async Task<SqlConnection> AbrirConexionAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var conexion = CrearConexion();
            if (conexion.State != ConnectionState.Open)
            {
                await conexion.OpenAsync(cancellationToken);
            }
            return conexion;
        }
        catch (SqlException ex)
        {
            throw new ExcepcionPersistencia($"No fue posible abrir la conexión a la base de datos SQL Server: {ex.Message}", ex.Number, ex);
        }
        catch (Exception ex) when (ex is not ExcepcionPersistencia)
        {
            throw new ExcepcionPersistencia("Error general al abrir la conexión con el servidor de base de datos.", ex);
        }
    }
}
