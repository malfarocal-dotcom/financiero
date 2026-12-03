using PrestamosFinancieros.Dominio.Excepciones;

namespace PrestamosFinancieros.Dominio.Enums;

/// <summary>
/// Estado financiero del cliente. Persistido en ClienteEstadoFinanciero (NCHAR(1)).
/// A= Aprobado, R= En revisión, S= Suspendido (según ClienteEstadoFinancieroCK en BDFinanciera.sql).
/// </summary>
public enum EstadoFinanciero
{
    Aprobado,
    EnRevision,
    Suspendido
}

public static class EstadoFinancieroExtensions
{
    public static char ACodigo(this EstadoFinanciero valor) => valor switch
    {
        EstadoFinanciero.Aprobado => 'A',
        EstadoFinanciero.EnRevision => 'R',
        EstadoFinanciero.Suspendido => 'S',
        _ => throw new PrestamosDomainException("ESTADO_FINANCIERO_INVALIDO", "Estado financiero no reconocido.")
    };

    public static EstadoFinanciero DesdeCodigo(char codigo) => char.ToUpperInvariant(codigo) switch
    {
        'A' => EstadoFinanciero.Aprobado,
        'R' => EstadoFinanciero.EnRevision,
        'S' => EstadoFinanciero.Suspendido,
        _ => throw new PrestamosDomainException("ESTADO_FINANCIERO_INVALIDO", $"Código de estado financiero no reconocido: '{codigo}'. Se esperaba A (Aprobado), R (En revisión) o S (Suspendido).")
    };
}
