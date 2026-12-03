using PrestamosFinancieros.Dominio.Enums;
using PrestamosFinancieros.Dominio.Excepciones;
using PrestamosFinancieros.Dominio.ObjetosValor;

namespace PrestamosFinancieros.Dominio.Entidades;

/// <summary>Agregado de cronograma con su cabecera y cuotas de solo lectura.</summary>
public sealed class Cronograma
{
    private readonly IReadOnlyList<DetalleCronograma> _detalles;

    public CronogramaId Id { get; }
    public PrestamoId PrestamoId { get; }
    public decimal Tem { get; }
    public decimal CuotaFija { get; }
    public int NumeroCuotas { get; }
    public DateTime FechaGeneracion { get; }
    public EstadoCronograma Estado { get; }
    public CondicionesCronograma? Condiciones { get; }
    public IReadOnlyList<DetalleCronograma> Detalles => _detalles;

    private Cronograma(CronogramaId id, PrestamoId prestamoId, decimal tem, decimal cuotaFija,
        int numeroCuotas, DateTime fechaGeneracion, EstadoCronograma estado,
        IReadOnlyList<DetalleCronograma> detalles, CondicionesCronograma? condiciones)
    {
        Id = id;
        PrestamoId = prestamoId;
        Tem = tem;
        CuotaFija = cuotaFija;
        NumeroCuotas = numeroCuotas;
        FechaGeneracion = fechaGeneracion;
        Estado = estado;
        Condiciones = condiciones;
        _detalles = detalles;
    }

    /// <summary>Construye un cronograma de solo lectura y verifica la secuencia.</summary>
    public static Cronograma Reconstruir(CronogramaId id, PrestamoId prestamoId, decimal tem,
        decimal cuotaFija, int numeroCuotas, DateTime fechaGeneracion, EstadoCronograma estado,
        IReadOnlyList<DetalleCronograma> detalles, CondicionesCronograma? condiciones = null)
    {
        if (tem < 0 || cuotaFija < 0 || numeroCuotas <= 0)
            throw new PrestamosDomainException("CRONOGRAMA_INVALIDO", "La cabecera del cronograma contiene valores inválidos.");

        var cronograma = new Cronograma(id, prestamoId, tem, cuotaFija, numeroCuotas,
            fechaGeneracion, estado, Array.AsReadOnly((detalles ?? throw new ArgumentNullException(nameof(detalles))).ToArray()), condiciones);
        cronograma.ValidarSecuencia();
        return cronograma;
    }

    public bool CoincideCon(Prestamo prestamo) => Condiciones is not null
        ? Condiciones == new CondicionesCronograma(prestamo.MontoSolicitado, prestamo.PlazoCuotas, prestamo.Tea, prestamo.FechaDesembolso)
        : NumeroCuotas == prestamo.PlazoCuotas && Tem == Math.Round(CalcularTem(prestamo.Tea), 8, MidpointRounding.AwayFromZero)
            && _detalles.Count > 0 && _detalles[0].SaldoAnterior == prestamo.MontoSolicitado
            && _detalles[0].FechaVencimiento == prestamo.FechaDesembolso.AddMonths(1);

    /// <summary>Calcula la TEM según RN-03: (1 + TEA)^(1/12) - 1.</summary>
    public static decimal CalcularTem(decimal tea)
    {
        if (tea < 0 || tea > 99.99999999m)
            throw new PrestamosDomainException("TEA_INVALIDA", "La TEA no puede ser negativa.");
        return (decimal)Math.Pow((double)(1m + tea), 1d / 12d) - 1m;
    }

    /// <summary>Comprueba CA-07 antes de guardar las cuotas.</summary>
    public void ValidarConsistencia(decimal montoPrestamo)
    {
        if (_detalles.Count != NumeroCuotas)
            throw new PrestamosDomainException("CRONOGRAMA_INCONSISTENTE", "La cantidad de cuotas no coincide con la cabecera del cronograma.");

        if (_detalles.Count == 0 || _detalles[0].SaldoAnterior != Math.Round(montoPrestamo, 2))
            throw new PrestamosDomainException("SALDO_INICIAL_INVALIDO", "El saldo inicial no coincide con el préstamo.");

        var amortizacionTotal = Math.Round(_detalles.Sum(x => x.Amortizacion), 2);
        if (amortizacionTotal != Math.Round(montoPrestamo, 2))
            throw new PrestamosDomainException("AMORTIZACION_INCONSISTENTE", "El total de amortizaciones no coincide con el monto del préstamo.");

        for (var indice = 0; indice < _detalles.Count; indice++)
        {
            var detalle = _detalles[indice];
            if (Math.Round(detalle.Interes + detalle.Amortizacion, 2) != Math.Round(detalle.Cuota, 2))
                throw new PrestamosDomainException("CUOTA_INCONSISTENTE", $"La cuota {detalle.NumeroCuota} no coincide con interés más amortización.");
            if (Math.Round(detalle.SaldoAnterior - detalle.Amortizacion, 2) != Math.Round(detalle.SaldoPendiente, 2))
                throw new PrestamosDomainException("SALDO_INCONSISTENTE", $"El saldo de la cuota {detalle.NumeroCuota} es inconsistente.");
            if (indice > 0 && Math.Round(_detalles[indice - 1].SaldoPendiente, 2) != Math.Round(detalle.SaldoAnterior, 2))
                throw new PrestamosDomainException("CONTINUIDAD_SALDO_INVALIDA", $"La cuota {detalle.NumeroCuota} no continúa el saldo de la cuota anterior.");
        }

        if (_detalles.Count > 0 && Math.Round(_detalles[^1].SaldoPendiente, 2) != 0m)
            throw new PrestamosDomainException("SALDO_FINAL_INVALIDO", "La última cuota debe dejar saldo pendiente igual a cero.");
    }

    /// <summary>Contrasta la TEM persistida con la fórmula indicada en la historia de usuario.</summary>
    public void ValidarTem(decimal tea)
    {
        var esperada = Math.Round(CalcularTem(tea), 8);
        if (Math.Abs(Tem - esperada) > 0.00000001m)
            throw new PrestamosDomainException("TEM_INCONSISTENTE", "La TEM del cronograma no coincide con la TEA del préstamo.");
    }

    private void ValidarSecuencia()
    {
        for (var indice = 0; indice < _detalles.Count; indice++)
        {
            if (_detalles[indice].NumeroCuota != indice + 1)
                throw new PrestamosDomainException("SECUENCIA_CUOTAS_INVALIDA", "Las cuotas del cronograma no tienen una secuencia correlativa.");
        }
    }
}
