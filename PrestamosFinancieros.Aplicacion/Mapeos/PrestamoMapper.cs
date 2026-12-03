using PrestamosFinancieros.Aplicacion.DTOs;
using PrestamosFinancieros.Dominio.Entidades;

namespace PrestamosFinancieros.Aplicacion.Mapeos;

public static class PrestamoMapper
{
    public static PrestamoDTO ADto(Prestamo p, Cliente? c, string? moneda = null, string? modalidad = null) => new(p.Id.Valor, p.ClienteId.Valor,
        c is null ? p.ClienteId.Valor : $"{c.Nombres} {c.ApellidoPaterno} {c.ApellidoMaterno}", p.TipoPrestamoId,
        p.MontoSolicitado, p.PlazoCuotas, p.Tea * 100m, p.ModalidadPagoId, p.FechaDesembolso,
        p.MonedaId, p.Estado.ToString(), p.Destino, p.Garantia, p.Observaciones, moneda ?? p.MonedaId, modalidad ?? p.ModalidadPagoId);
}
