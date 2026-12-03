using PrestamosFinancieros.Dominio.Excepciones;

namespace PrestamosFinancieros.Dominio.Enums;

/// <summary>
/// Estado civil del cliente. Persistido en ClienteEstadoCivil (NCHAR(1)).
/// S= Soltero, C= Casado, V= Viudo, D= Divorciado (según ClienteEstadoCivilCK).
/// </summary>
public enum EstadoCivil
{
    Soltero,
    Casado,
    Viudo,
    Divorciado
}

public static class EstadoCivilExtensions
{
    public static char ACodigo(this EstadoCivil valor) => valor switch
    {
        EstadoCivil.Soltero => 'S',
        EstadoCivil.Casado => 'C',
        EstadoCivil.Viudo => 'V',
        EstadoCivil.Divorciado => 'D',
        _ => throw new PrestamosDomainException("ESTADO_CIVIL_INVALIDO", "Estado civil no reconocido.")
    };

    public static EstadoCivil DesdeCodigo(char codigo) => char.ToUpperInvariant(codigo) switch
    {
        'S' => EstadoCivil.Soltero,
        'C' => EstadoCivil.Casado,
        'V' => EstadoCivil.Viudo,
        'D' => EstadoCivil.Divorciado,
        _ => throw new PrestamosDomainException("ESTADO_CIVIL_INVALIDO", $"Código de estado civil no reconocido: '{codigo}'.")
    };
}
