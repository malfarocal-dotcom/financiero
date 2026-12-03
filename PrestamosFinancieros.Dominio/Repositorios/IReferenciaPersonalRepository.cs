using PrestamosFinancieros.Dominio.Entidades;
using PrestamosFinancieros.Dominio.ObjetosValor;

namespace PrestamosFinancieros.Dominio.Repositorios;

/// <summary>Puerto del repositorio de Referencia Personal, alineado a spReferenciasPersonales*.</summary>
public interface IReferenciaPersonalRepository
{
    Task<ReferenciaPersonal?> ObtenerPorIdAsync(ReferenciaPersonalId id, CancellationToken cancellationToken = default);

    /// <summary>Consulta las referencias asociadas al cliente mediante el JOIN normalizado.</summary>
    Task<IReadOnlyList<ReferenciaPersonal>> ListarPorClienteIdAsync(ClienteId clienteId, CancellationToken cancellationToken = default);

    Task<bool> ExisteConNumeroDocumentoAsync(string numeroDocumento, ReferenciaPersonalId? excluirId = null, CancellationToken cancellationToken = default);

    Task AgregarAsync(ReferenciaPersonal referencia, CancellationToken cancellationToken = default);

    Task ActualizarAsync(ReferenciaPersonal referencia, CancellationToken cancellationToken = default);

    /// <summary>Eliminación física, igual que spReferenciasPersonalesEliminar.</summary>
    Task EliminarAsync(ReferenciaPersonalId id, CancellationToken cancellationToken = default);
}
