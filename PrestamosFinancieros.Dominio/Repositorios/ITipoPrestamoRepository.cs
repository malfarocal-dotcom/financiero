using PrestamosFinancieros.Dominio.Entidades;

namespace PrestamosFinancieros.Dominio.Repositorios;

/// <summary>Consulta la política de monto, plazo y TEA del tipo de préstamo.</summary>
public interface ITipoPrestamoRepository
{
    Task<TipoPrestamo?> ObtenerPorIdAsync(string tipoPrestamoId, CancellationToken cancellationToken = default);
}
