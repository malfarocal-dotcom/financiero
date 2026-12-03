using Microsoft.Extensions.Logging;
using PrestamosFinancieros.Aplicacion.DTOs;
using PrestamosFinancieros.Aplicacion.Interfaces;
using PrestamosFinancieros.Aplicacion.Mapeos;
using PrestamosFinancieros.Aplicacion.Resultados;
using PrestamosFinancieros.Dominio.Entidades;
using PrestamosFinancieros.Dominio.Excepciones;
using PrestamosFinancieros.Dominio.ObjetosValor;
using PrestamosFinancieros.Dominio.Repositorios;
using PrestamosFinancieros.Dominio.Servicios;

namespace PrestamosFinancieros.Aplicacion.Servicios;

public sealed class CronogramaAppService(IPrestamoRepository prestamos, ICronogramaRepository cronogramas,
    ICronogramaDomainService dominio, IClienteRepository clientes, ICatalogosRegistroPrestamoRepository catalogos,
    ITransaccionNegocio transaccion, ILogger<CronogramaAppService> logger)
    : ServicioAplicacion(logger), ICronogramaAppService
{
    public Task<ResultadoOperacion<IReadOnlyList<OpcionDTO>>> BuscarPrestamosAsync(string? buscar, CancellationToken ct = default) =>
        EjecutarAsync<IReadOnlyList<OpcionDTO>>(async () =>
        {
            if (buscar?.Length > 100) throw new PrestamosDomainException("BUSQUEDA_INVALIDA", "La búsqueda admite hasta 100 caracteres.");
            return (await prestamos.BuscarParaCronogramaAsync(buscar, ct)).Select(p => new OpcionDTO(p.Id, p.Descripcion)).ToList();
        }, "", ct);

    public Task<ResultadoOperacion<FichaCronogramaDTO>> ConsultarAsync(string prestamoId, CancellationToken ct = default) =>
        EjecutarAsync(async () =>
        {
            var p = await prestamos.ObtenerPorIdAsync(PrestamoId.Crear(prestamoId), ct)
                ?? throw new PrestamoNoEncontradoException(prestamoId);
            var c = await cronogramas.ObtenerActivoAsync(p.Id, ct);
            var moneda = (await catalogos.ListarMonedasAsync(ct)).FirstOrDefault(x => x.Id == p.MonedaId)?.Descripcion;
            var modalidad = (await catalogos.ListarModalidadesAsync(ct)).FirstOrDefault(x => x.Id == p.ModalidadPagoId)?.Descripcion;
            var cambio = c is not null && !c.CoincideCon(p);
            return new FichaCronogramaDTO(PrestamoMapper.ADto(p, await clientes.ObtenerPorIdAsync(p.ClienteId, ct), moneda, modalidad),
                c is null ? null : Mapear(c), p.EstaVigente && (c is null || cambio), cambio);
        }, "", ct);

    public Task<ResultadoOperacion<CronogramaDTO>> GenerarAsync(string prestamoId, CancellationToken ct = default) =>
        EjecutarAsync(() => transaccion.EjecutarAsync(async () => Mapear(
            await dominio.GenerarAsync(PrestamoId.Crear(prestamoId), ct)), ct), "Cronograma generado correctamente.", ct);

    private static CronogramaDTO Mapear(Cronograma c) => new(c.Id.Valor, c.Tem * 100m, c.CuotaFija, c.FechaGeneracion,
        c.Detalles.Select(d => new CuotaCronogramaDTO(d.NumeroCuota, d.FechaVencimiento, d.SaldoAnterior,
            d.Interes, d.Amortizacion, d.Cuota, d.SaldoPendiente)).ToList(),
        c.Detalles.Sum(d => d.Interes), c.Detalles.Sum(d => d.Amortizacion), c.Detalles.Sum(d => d.Cuota));
}
