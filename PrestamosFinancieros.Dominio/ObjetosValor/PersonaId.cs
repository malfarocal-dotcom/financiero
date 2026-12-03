using System.Text.RegularExpressions;
using PrestamosFinancieros.Dominio.Excepciones;

namespace PrestamosFinancieros.Dominio.ObjetosValor;

/// <summary>
/// Identificador de una fila de <c>Personas</c>. La longitud y el prefijo respetan
/// la columna NCHAR(8) utilizada por la base de datos existente.
/// </summary>
public sealed record PersonaId
{
    private static readonly Regex Formato = new(@"^PER\d{5}$", RegexOptions.Compiled);

    public string Valor { get; }

    private PersonaId(string valor) => Valor = valor;

    public static PersonaId Crear(string? valor)
    {
        var codigo = valor?.Trim() ?? string.Empty;
        if (!Formato.IsMatch(codigo))
            throw new CodigoInvalidoException("Persona", "PER##### (3 letras + 5 dígitos)");

        return new PersonaId(codigo);
    }

    public static PersonaId Generar(int correlativo)
    {
        if (correlativo is < 1 or > 99999)
            throw new CodigoInvalidoException("Persona", "el correlativo debe estar entre 1 y 99999");

        return new PersonaId($"PER{correlativo:D5}");
    }

    public override string ToString() => Valor;
}
