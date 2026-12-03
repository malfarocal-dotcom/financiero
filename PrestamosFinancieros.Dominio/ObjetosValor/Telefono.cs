using System.Text.RegularExpressions;
using PrestamosFinancieros.Dominio.Excepciones;

namespace PrestamosFinancieros.Dominio.ObjetosValor;

/// <summary>
/// Número de celular válido: 9 dígitos, inicia en 9 (columna NVARCHAR(20)).
/// </summary>
public sealed record Telefono
{
    private static readonly Regex FormatoCelularPeru = new(@"^9\d{8}$", RegexOptions.Compiled);

    public string Numero { get; }

    private Telefono(string numero) => Numero = numero;

    /// <exception cref="TelefonoInvalidoException">Si el número no cumple el formato celular peruano.</exception>
    public static Telefono Crear(string? numero)
    {
        if (string.IsNullOrWhiteSpace(numero))
            throw new TelefonoInvalidoException(numero ?? string.Empty);

        var numeroLimpio = numero.Trim().Replace(" ", string.Empty).Replace("-", string.Empty);

        if (!FormatoCelularPeru.IsMatch(numeroLimpio))
            throw new TelefonoInvalidoException(numero);

        return new Telefono(numeroLimpio);
    }

    public override string ToString() => Numero;
}
