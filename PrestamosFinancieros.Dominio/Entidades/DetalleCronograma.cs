using PrestamosFinancieros.Dominio.Enums;
using PrestamosFinancieros.Dominio.Excepciones;

namespace PrestamosFinancieros.Dominio.Entidades;

/// <summary>Cuota inmutable calculada por el servicio de dominio.</summary>
public sealed class DetalleCronograma
{
    public string Id { get; }
    public int NumeroCuota { get; }
    public DateOnly FechaVencimiento { get; }
    public decimal SaldoAnterior { get; }
    public decimal Interes { get; }
    public decimal Amortizacion { get; }
    public decimal Cuota { get; }
    public decimal SaldoPendiente { get; }
    public EstadoDetalleCronograma Estado { get; }

    public DetalleCronograma(string id, int numeroCuota, DateOnly fechaVencimiento,
        decimal saldoAnterior, decimal interes, decimal amortizacion, decimal cuota,
        decimal saldoPendiente, EstadoDetalleCronograma estado)
    {
        if (string.IsNullOrWhiteSpace(id) || id.Trim().Length != 8)
            throw new CodigoInvalidoException("DetalleCronograma", "8 caracteres");
        if (numeroCuota <= 0)
            throw new PrestamosDomainException("NUMERO_CUOTA_INVALIDO", "El número de cuota debe ser mayor a cero.");
        if (saldoAnterior < 0 || interes < 0 || amortizacion < 0 || cuota < 0 || saldoPendiente < 0)
            throw new PrestamosDomainException("IMPORTE_CUOTA_INVALIDO", "Los importes del cronograma no pueden ser negativos.");

        Id = id.Trim();
        NumeroCuota = numeroCuota;
        FechaVencimiento = fechaVencimiento;
        SaldoAnterior = saldoAnterior;
        Interes = interes;
        Amortizacion = amortizacion;
        Cuota = cuota;
        SaldoPendiente = saldoPendiente;
        Estado = estado;
    }
}
