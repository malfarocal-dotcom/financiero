using System.Text.RegularExpressions;
using PrestamosFinancieros.Dominio.Excepciones;

namespace PrestamosFinancieros.Dominio.ObjetosValor;

/// <summary>Identificador fuertemente tipado del Cónyuge. Formato: "CON" + 5 dígitos (NCHAR(8)).</summary>
public sealed record ConyugeId
{
    private const string Prefijo = "CON";
    private static readonly Regex Formato = new(@"^CON\d{5}$", RegexOptions.Compiled);

    public string Valor { get; }

    private ConyugeId(string valor) => Valor = valor;

    public static ConyugeId Crear(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor) || !Formato.IsMatch(valor.Trim()))
            throw new CodigoInvalidoException("Cónyuge", "CON##### (3 letras + 5 dígitos)");

        return new ConyugeId(valor.Trim());
    }

    public static ConyugeId Generar(int numeroCorrelativo)
    {
        if (numeroCorrelativo is < 1 or > 99999)
            throw new CodigoInvalidoException("Cónyuge", "el correlativo debe estar entre 1 y 99999");

        return new ConyugeId($"{Prefijo}{numeroCorrelativo:D5}");
    }

    public override string ToString() => Valor;
}
