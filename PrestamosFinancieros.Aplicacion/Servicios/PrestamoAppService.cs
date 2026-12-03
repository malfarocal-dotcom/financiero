using Microsoft.Extensions.Logging;
using PrestamosFinancieros.Aplicacion.DTOs;
using PrestamosFinancieros.Aplicacion.Interfaces;
using PrestamosFinancieros.Aplicacion.Mapeos;
using PrestamosFinancieros.Aplicacion.Resultados;
using PrestamosFinancieros.Dominio.Excepciones;
using PrestamosFinancieros.Dominio.Repositorios;
using PrestamosFinancieros.Dominio.Servicios;

namespace PrestamosFinancieros.Aplicacion.Servicios;

public sealed class PrestamoAppService(IPrestamoDomainService dominio,
    IClienteRepository clientes, ICatalogosRegistroPrestamoRepository catalogos, ITransaccionNegocio transaccion,
    ILogger<PrestamoAppService> logger) : ServicioAplicacion(logger), IPrestamoAppService
{
    public Task<ResultadoOperacion<PrestamoDTO>> RegistrarAsync(string usuarioId, RegistroPrestamoDTO datos,
        CancellationToken ct = default) => EjecutarAsync(() => transaccion.EjecutarAsync(async () =>
    {
        if (datos.TeaPorcentaje < 0 || datos.TeaPorcentaje > 9999.999999m)
            throw new PrestamosDomainException("TEA_INVALIDA", "La TEA ingresada no es válida.");
        var empleado = await catalogos.ObtenerEmpleadoPorUsuarioAsync(usuarioId, ct)
            ?? throw new PrestamosDomainException("EMPLEADO_NO_ASOCIADO", "Tu usuario debe estar asociado a un único empleado activo para registrar préstamos.");
        var p = await dominio.RegistrarAsync(empleado, datos.ClienteId, datos.TipoPrestamoId, datos.Monto,
            datos.PlazoCuotas, datos.TeaPorcentaje / 100m, datos.ModalidadPagoId, datos.FechaDesembolso,
            datos.MonedaId, datos.Destino, datos.Garantia, datos.Observaciones, ct);
        return PrestamoMapper.ADto(p, await clientes.ObtenerPorIdAsync(p.ClienteId, ct));
    }, ct), "Préstamo registrado correctamente.", ct);

    public Task<ResultadoOperacion<CatalogosPrestamoDTO>> CatalogosAsync(CancellationToken ct = default) => EjecutarAsync(async () =>
        new CatalogosPrestamoDTO(Opciones(await catalogos.BuscarClientesActivosAsync(null, ct)),
            (await catalogos.ListarTiposAsync(ct)).Select(t => new OpcionDTO(t.Id, DescribirTipo(t))).ToList(), Opciones(await catalogos.ListarModalidadesAsync(ct)),
            Opciones(await catalogos.ListarMonedasAsync(ct))), "", ct);

    public Task<ResultadoOperacion<IReadOnlyList<OpcionDTO>>> BuscarClientesAsync(string? buscar, CancellationToken ct = default) =>
        EjecutarAsync<IReadOnlyList<OpcionDTO>>(async () =>
        {
            if (buscar?.Length > 100) throw new PrestamosDomainException("BUSQUEDA_INVALIDA", "La búsqueda admite hasta 100 caracteres.");
            return Opciones(await catalogos.BuscarClientesActivosAsync(buscar, ct));
        }, "", ct);

    private static IReadOnlyList<OpcionDTO> Opciones(IReadOnlyList<PrestamosFinancieros.Dominio.Entidades.OpcionCatalogo> lista) =>
        lista.Select(x => new OpcionDTO(x.Id, x.Descripcion)).ToList();

    private static string DescribirTipo(PrestamosFinancieros.Dominio.Entidades.TipoPrestamo t) =>
        $"{t.Descripcion} · Monto {t.MontoMinimo:N2} a {t.MontoMaximo:N2} · Cuotas {t.PlazoMinimo:0} a {t.PlazoMaximo:0} · TEA {t.TeaMinima * 100:0.##}% a {t.TeaMaxima * 100:0.##}%";
}
