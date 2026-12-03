using System.Text.RegularExpressions;
using PrestamosFinancieros.Dominio.Excepciones;

namespace PrestamosFinancieros.Dominio.ObjetosValor;

/// <summary>Identificador de cronograma compatible con Cronogramas.CronogramaID (NCHAR(8)).</summary>
public sealed record CronogramaId
{
    private static readonly Regex Formato = new(@"^CRO\d{5}$", RegexOptions.Compiled);

    public string Valor { get; }

    private CronogramaId(string valor) => Valor = valor;

    public static CronogramaId Crear(string? valor)
    {
        var codigo = valor?.Trim() ?? string.Empty;
        if (!Formato.IsMatch(codigo))
            throw new CodigoInvalidoException("Cronograma", "CRO##### (3 letras + 5 dígitos)");

        return new CronogramaId(codigo);
    }

    public static CronogramaId Generar(int correlativo)
    {
        if (correlativo is < 1 or > 99999)
            throw new CodigoInvalidoException("Cronograma", "el correlativo debe estar entre 1 y 99999");

        return new CronogramaId($"CRO{correlativo:D5}");
    }

    public override string ToString() => Valor;
}
