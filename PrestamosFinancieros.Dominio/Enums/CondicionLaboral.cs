using PrestamosFinancieros.Dominio.Excepciones;

namespace PrestamosFinancieros.Dominio.Enums;

/// <summary>
/// Condición laboral del cliente. Persistido en ClienteCondicionLaboral (NCHAR(1)).
/// E= Empleado, D= Desempleado (según ClienteCondicionLaboralCK en BDFinanciera.sql).
/// </summary>
public enum CondicionLaboral
{
    Empleado,
    Desempleado
}

public static class CondicionLaboralExtensions
{
    public static char ACodigo(this CondicionLaboral valor) => valor switch
    {
        CondicionLaboral.Empleado => 'E',
        CondicionLaboral.Desempleado => 'D',
        _ => throw new PrestamosDomainException("CONDICION_LABORAL_INVALIDA", "Condición laboral no reconocida.")
    };

    public static CondicionLaboral DesdeCodigo(char codigo) => char.ToUpperInvariant(codigo) switch
    {
        'E' => CondicionLaboral.Empleado,
        'D' => CondicionLaboral.Desempleado,
        _ => throw new PrestamosDomainException("CONDICION_LABORAL_INVALIDA", $"Código de condición laboral no reconocido: '{codigo}'. Se esperaba E (Empleado) o D (Desempleado).")
    };
}
