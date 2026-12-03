using PrestamosFinancieros.Dominio.Excepciones;

namespace PrestamosFinancieros.Dominio.Enums;

/// <summary>Estado de cada cuota del cronograma: pendiente o cancelada.</summary>
public enum EstadoDetalleCronograma
{
    Pendiente,
    Cancelada
}

public static class EstadoDetalleCronogramaExtensions
{
    public static char ACodigo(this EstadoDetalleCronograma estado) => estado switch
    {
        EstadoDetalleCronograma.Pendiente => 'P',
        EstadoDetalleCronograma.Cancelada => 'C',
        _ => throw new PrestamosDomainException("ESTADO_CUOTA_INVALIDO", "Estado de cuota no reconocido.")
    };

    public static EstadoDetalleCronograma DesdeCodigo(char codigo) => char.ToUpperInvariant(codigo) switch
    {
        'P' => EstadoDetalleCronograma.Pendiente,
        'C' => EstadoDetalleCronograma.Cancelada,
        _ => throw new PrestamosDomainException("ESTADO_CUOTA_INVALIDO", $"Código de cuota no reconocido: '{codigo}'.")
    };
}
