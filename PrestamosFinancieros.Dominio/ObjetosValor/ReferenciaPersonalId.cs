using System.Text.RegularExpressions;
using PrestamosFinancieros.Dominio.Excepciones;

namespace PrestamosFinancieros.Dominio.ObjetosValor;

/// <summary>Identificador fuertemente tipado de la Referencia Personal. Formato: "REF" + 5 dígitos (NCHAR(8)).</summary>
public sealed record ReferenciaPersonalId
{
    private const string Prefijo = "REF";
    private static readonly Regex Formato = new(@"^REF\d{5}$", RegexOptions.Compiled);

    public string Valor { get; }

    private ReferenciaPersonalId(string valor) => Valor = valor;

    public static ReferenciaPersonalId Crear(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor) || !Formato.IsMatch(valor.Trim()))
            throw new CodigoInvalidoException("Referencia Personal", "REF##### (3 letras + 5 dígitos)");

        return new ReferenciaPersonalId(valor.Trim());
    }

    public static ReferenciaPersonalId Generar(int numeroCorrelativo)
    {
        if (numeroCorrelativo is < 1 or > 99999)
            throw new CodigoInvalidoException("Referencia Personal", "el correlativo debe estar entre 1 y 99999");

        return new ReferenciaPersonalId($"{Prefijo}{numeroCorrelativo:D5}");
    }

    public override string ToString() => Valor;
}
