using Microsoft.Extensions.Logging;
using PrestamosFinancieros.Aplicacion.Resultados;
using PrestamosFinancieros.Dominio.Excepciones;

namespace PrestamosFinancieros.Aplicacion.Servicios;

public abstract class ServicioAplicacion(ILogger logger)
{
    protected async Task<ResultadoOperacion<T>> EjecutarAsync<T>(Func<Task<T>> accion, string mensaje, CancellationToken ct)
    {
        try { return ResultadoOperacion<T>.Exitoso(await accion(), mensaje); }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
        catch (PrestamosDomainException ex) { return ResultadoOperacion<T>.Error(ex.Message, ex.Codigo); }
        catch (Exception ex)
        {
            logger.LogError(ex, "No se pudo completar la operación de crédito.");
            return ResultadoOperacion<T>.Error("No se pudo completar la operación. Inténtalo nuevamente.", "ERROR_OPERACION");
        }
    }
}
