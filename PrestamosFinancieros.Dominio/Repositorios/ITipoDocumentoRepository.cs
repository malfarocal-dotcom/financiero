using PrestamosFinancieros.Dominio.Entidades;

namespace PrestamosFinancieros.Dominio.Repositorios;

public interface ITipoDocumentoRepository
{
    Task<IReadOnlyList<TipoDocumento>> ListarActivosAsync(CancellationToken cancellationToken = default);
}
