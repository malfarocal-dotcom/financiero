using PrestamosFinancieros.Dominio.Excepciones;

namespace PrestamosFinancieros.Dominio.Enums;

/// <summary>Estado persistido de la cabecera del cronograma.</summary>
public enum EstadoCronograma
{
    Activo,
    Inactivo
}

public static class EstadoCronogramaExtensions
{
    public static char ACodigo(this EstadoCronograma estado) => estado switch
    {
        EstadoCronograma.Activo => 'A',
        EstadoCronograma.Inactivo => 'I',
        _ => throw new PrestamosDomainException("ESTADO_CRONOGRAMA_INVALIDO", "Estado de cronograma no reconocido.")
    };

    public static EstadoCronograma DesdeCodigo(char codigo) => char.ToUpperInvariant(codigo) switch
    {
        'A' => EstadoCronograma.Activo,
        'I' => EstadoCronograma.Inactivo,
        _ => throw new PrestamosDomainException("ESTADO_CRONOGRAMA_INVALIDO", $"Código de cronograma no reconocido: '{codigo}'.")
    };
}
