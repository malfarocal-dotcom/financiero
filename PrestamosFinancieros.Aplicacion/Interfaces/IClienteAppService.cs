using PrestamosFinancieros.Aplicacion.DTOs;
using PrestamosFinancieros.Aplicacion.Resultados;

namespace PrestamosFinancieros.Aplicacion.Interfaces;

public interface IClienteAppService
{
    Task<ResultadoOperacion<PaginaClientesDTO>> ListarClientesAsync(int pagina = 1, int cantidad = 20, CancellationToken cancellationToken = default);
    Task<ResultadoOperacion<ClienteDTO>> ObtenerClienteAsync(string clienteId, CancellationToken cancellationToken = default);
    Task<ResultadoOperacion<IReadOnlyList<TipoDocumentoDTO>>> ListarTiposDocumentoAsync(CancellationToken cancellationToken = default);
    Task<ResultadoOperacion<ClienteDTO>> RegistrarClienteAsync(ClienteDTO dto, CancellationToken cancellationToken = default);
    Task<ResultadoOperacion<ClienteDTO>> ActualizarClienteAsync(ClienteDTO dto, CancellationToken cancellationToken = default);
    Task<ResultadoOperacion> DesactivarClienteAsync(string clienteId, CancellationToken cancellationToken = default);
}
