namespace PrestamosFinancieros.Aplicacion.DTOs;

public sealed class RegistroPrestamoDTO
{
    public string ClienteId { get; set; } = "";
    public string TipoPrestamoId { get; set; } = "";
    public decimal Monto { get; set; }
    public int PlazoCuotas { get; set; }
    public decimal TeaPorcentaje { get; set; }
    public string ModalidadPagoId { get; set; } = "";
    public DateOnly FechaDesembolso { get; set; }
    public string MonedaId { get; set; } = "";
    public string? Destino { get; set; }
    public string? Garantia { get; set; }
    public string? Observaciones { get; set; }
}

public sealed record PrestamoDTO(string Id, string ClienteId, string Cliente, string TipoPrestamoId,
    decimal Monto, int PlazoCuotas, decimal TeaPorcentaje, string ModalidadPagoId, DateOnly FechaDesembolso,
    string MonedaId, string Estado, string? Destino, string? Garantia, string? Observaciones,
    string Moneda = "", string ModalidadPago = "");
public sealed record OpcionDTO(string Id, string Descripcion);
public sealed record CatalogosPrestamoDTO(IReadOnlyList<OpcionDTO> Clientes, IReadOnlyList<OpcionDTO> Tipos,
    IReadOnlyList<OpcionDTO> Modalidades, IReadOnlyList<OpcionDTO> Monedas);
