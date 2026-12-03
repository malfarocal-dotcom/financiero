using System.Text.RegularExpressions;
using PrestamosFinancieros.Dominio.Excepciones;

namespace PrestamosFinancieros.Dominio.ObjetosValor;

/// <summary>Identificador de préstamo compatible con Prestamos.PrestamoID (NCHAR(8)).</summary>
public sealed record PrestamoId
{
    private static readonly Regex Formato = new(@"^PRE\d{5}$", RegexOptions.Compiled);

    public string Valor { get; }

    private PrestamoId(string valor) => Valor = valor;

    public static PrestamoId Crear(string? valor)
    {
        var codigo = valor?.Trim() ?? string.Empty;
        if (!Formato.IsMatch(codigo))
            throw new CodigoInvalidoException("Préstamo", "PRE##### (3 letras + 5 dígitos)");

        return new PrestamoId(codigo);
    }

    public static PrestamoId Generar(int correlativo)
    {
        if (correlativo is < 1 or > 99999)
            throw new CodigoInvalidoException("Préstamo", "el correlativo debe estar entre 1 y 99999");

        return new PrestamoId($"PRE{correlativo:D5}");
    }

    public override string ToString() => Valor;
}
