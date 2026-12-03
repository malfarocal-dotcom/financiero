using PrestamosFinancieros.Dominio.Excepciones;

namespace PrestamosFinancieros.Dominio.Enums;

/// <summary>
/// Representa el estado de un préstamo financiero en el sistema (columna PrestamoEstado en dbo.Prestamos).
/// Valores permitidos: 'A' = Activo, 'M' = Moroso, 'I' = Incumplimiento, 'C' = Cancelado.
/// </summary>
public enum EstadoPrestamo
{
    Activo,
    Moroso,
    Incumplimiento,
    Cancelado
}

public static class EstadoPrestamoExtensions
{
    public static char ACodigo(this EstadoPrestamo estado) => estado switch
    {
        EstadoPrestamo.Activo => 'A',
        EstadoPrestamo.Moroso => 'M',
        EstadoPrestamo.Incumplimiento => 'I',
        EstadoPrestamo.Cancelado => 'C',
        _ => throw new PrestamosDomainException("ESTADO_PRESTAMO_INVALIDO", "Estado de préstamo no reconocido.")
    };

    public static EstadoPrestamo DesdeCodigo(char codigo) => char.ToUpperInvariant(codigo) switch
    {
        'A' => EstadoPrestamo.Activo,
        'M' => EstadoPrestamo.Moroso,
        'I' => EstadoPrestamo.Incumplimiento,
        'C' => EstadoPrestamo.Cancelado,
        _ => throw new PrestamosDomainException("ESTADO_PRESTAMO_INVALIDO", $"Código de estado de préstamo no reconocido: '{codigo}'.")
    };
}
