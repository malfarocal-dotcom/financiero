using Microsoft.Extensions.DependencyInjection;
using PrestamosFinancieros.Dominio.Repositorios;
using PrestamosFinancieros.Persistencia.AccesoDatos;
using PrestamosFinancieros.Persistencia.Conexion;

namespace PrestamosFinancieros.Persistencia.InyeccionDependencias;

/// <summary>
/// Provee métodos de extensión para el registro de los servicios de persistencia en el contenedor de dependencias.
/// </summary>
public static class RegistroPersistencia
{
    /// <summary>
    /// Registra únicamente conexiones, repositorios SQL y la transacción compartida.
    /// </summary>
    public static IServiceCollection AgregarPersistencia(this IServiceCollection services)
    {
        if (services == null)
            throw new ArgumentNullException(nameof(services));

        services.AddSingleton<IConexionSqlServer, ConexionSqlServer>();
        services.AddScoped<ITransaccionNegocio, TransaccionNegocio>();
        services.AddScoped<IClienteRepository, ClienteDAO>();
        services.AddScoped<ITipoDocumentoRepository, TipoDocumentoDAO>();
        services.AddScoped<IUsuarioRepository, UsuarioDAO>();

        services.AddScoped<IConyugeRepository, ConyugeDAO>();
        services.AddScoped<IReferenciaPersonalRepository, ReferenciaPersonalDAO>();

        services.AddScoped<IPrestamoRepository, PrestamoDAO>();
        services.AddScoped<ICronogramaRepository, CronogramaDAO>();

        services.AddScoped<ICatalogosRegistroPrestamoRepository, CatalogosRegistroPrestamoDAO>();
        services.AddScoped<ITipoPrestamoRepository, TipoPrestamoDAO>();
        services.AddScoped<ICatalogoPrestamoRepository, CatalogoPrestamoDAO>();
        services.AddScoped<ISecuenciaCorrelativa, SecuenciaCorrelativaSqlServer>();

        return services;
    }
}
