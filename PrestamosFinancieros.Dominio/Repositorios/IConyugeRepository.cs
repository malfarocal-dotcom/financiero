using PrestamosFinancieros.Dominio.Entidades;
using PrestamosFinancieros.Dominio.ObjetosValor;

namespace PrestamosFinancieros.Dominio.Repositorios;

/// <summary>Puerto del cónyuge; las escrituras usan los SP y las lecturas reconstruyen el JOIN con Personas.</summary>
public interface IConyugeRepository
{
    Task<Conyuge?> ObtenerPorIdAsync(ConyugeId id, CancellationToken cancellationToken = default);

    Task<Conyuge?> ObtenerPorClienteIdAsync(ClienteId clienteId, CancellationToken cancellationToken = default);

    Task<bool> ExisteParaClienteAsync(ClienteId clienteId, ConyugeId? excluirId = null, CancellationToken cancellationToken = default);

    Task<bool> ExisteConNumeroDocumentoAsync(string numeroDocumento, ConyugeId? excluirId = null, CancellationToken cancellationToken = default);

    Task AgregarAsync(Conyuge conyuge, CancellationToken cancellationToken = default);

    Task ActualizarAsync(Conyuge conyuge, CancellationToken cancellationToken = default);

    /// <summary>Elimina físicamente la relación mediante spConyuguesEliminar.</summary>
    Task EliminarAsync(ConyugeId id, CancellationToken cancellationToken = default);
}
