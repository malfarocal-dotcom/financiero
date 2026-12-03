using PrestamosFinancieros.Dominio.Entidades;
using PrestamosFinancieros.Dominio.ObjetosValor;

namespace PrestamosFinancieros.Dominio.Repositorios;

public interface ICronogramaRepository
{
    Task<Cronograma?> ObtenerActivoAsync(PrestamoId prestamoId, CancellationToken ct = default);
    Task GuardarAsync(Cronograma cronograma, CancellationToken ct = default);
}
