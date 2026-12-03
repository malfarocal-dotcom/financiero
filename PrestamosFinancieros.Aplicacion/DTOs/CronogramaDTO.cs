namespace PrestamosFinancieros.Aplicacion.DTOs;

public sealed record CuotaCronogramaDTO(int Numero, DateOnly Vencimiento, decimal SaldoAnterior,
    decimal Interes, decimal Amortizacion, decimal Cuota, decimal SaldoPendiente);
public sealed record CronogramaDTO(string Id, decimal TemPorcentaje, decimal CuotaFija,
    DateTime FechaGeneracion, IReadOnlyList<CuotaCronogramaDTO> Cuotas, decimal TotalIntereses,
    decimal TotalAmortizacion, decimal TotalPagar);
public sealed record FichaCronogramaDTO(PrestamoDTO Prestamo, CronogramaDTO? Cronograma,
    bool PuedeGenerar, bool CondicionesCambiaron);
