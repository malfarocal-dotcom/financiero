namespace PrestamosFinancieros.Dominio.Repositorios;

/// <summary>Verifica las referencias activas exigidas por spPrestamosGuardar.</summary>
public interface ICatalogoPrestamoRepository
{
    Task<bool> EmpleadoEstaActivoAsync(string empleadoId, CancellationToken cancellationToken = default);
    Task<bool> ModalidadPagoEstaActivaAsync(string modalidadPagoId, CancellationToken cancellationToken = default);
    Task<bool> MonedaEstaActivaAsync(string monedaId, CancellationToken cancellationToken = default);
}
