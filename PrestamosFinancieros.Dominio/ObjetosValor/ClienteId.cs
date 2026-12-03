using System.Text.RegularExpressions;
using PrestamosFinancieros.Dominio.Excepciones;

namespace PrestamosFinancieros.Dominio.ObjetosValor;

/// <summary>
/// Identificador fuertemente tipado del Cliente. Formato: "CLI" + 5 dígitos (total 8 = NCHAR(8)).
/// </summary>
public sealed record ClienteId
{
    private const string Prefijo = "CLI";
    private static readonly Regex Formato = new(@"^CLI\d{5}$", RegexOptions.Compiled);

    public string Valor { get; }

    private ClienteId(string valor) => Valor = valor;

    /// <summary>Reconstruye un ClienteId ya existente (ej. leído de la base de datos).</summary>
    public static ClienteId Crear(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor) || !Formato.IsMatch(valor.Trim()))
            throw new CodigoInvalidoException("Cliente", "CLI##### (3 letras + 5 dígitos)");

        return new ClienteId(valor.Trim());
    }

    /// <summary>Genera un nuevo ClienteId a partir del siguiente número correlativo.</summary>
    public static ClienteId Generar(int numeroCorrelativo)
    {
        if (numeroCorrelativo is < 1 or > 99999)
            throw new CodigoInvalidoException("Cliente", "el correlativo debe estar entre 1 y 99999");

        return new ClienteId($"{Prefijo}{numeroCorrelativo:D5}");
    }

    public override string ToString() => Valor;
}
