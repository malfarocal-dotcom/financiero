using System.Text.RegularExpressions;
using PrestamosFinancieros.Dominio.Excepciones;

namespace PrestamosFinancieros.Dominio.ObjetosValor;

/// <summary>Value Object que representa un correo electrónico válido (columna NVARCHAR(50)).</summary>
public sealed record CorreoElectronico
{
    private const int LongitudMaxima = 50;

    private static readonly Regex FormatoCorreo = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public string Valor { get; }

    private CorreoElectronico(string valor) => Valor = valor;

    /// <exception cref="CorreoInvalidoException">Si el formato no es válido o excede la longitud de columna.</exception>
    public static CorreoElectronico Crear(string? correo)
    {
        if (string.IsNullOrWhiteSpace(correo))
            throw new CorreoInvalidoException(correo ?? string.Empty);

        var correoLimpio = correo.Trim().ToLowerInvariant();

        if (correoLimpio.Length > LongitudMaxima || !FormatoCorreo.IsMatch(correoLimpio))
            throw new CorreoInvalidoException(correo);

        return new CorreoElectronico(correoLimpio);
    }

    public override string ToString() => Valor;
}
