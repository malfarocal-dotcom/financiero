using PrestamosFinancieros.Dominio.Excepciones;

namespace PrestamosFinancieros.Dominio.ObjetosValor;

/// <summary>
/// Número de documento de identidad (ClienteNumeroDocumento / ConyugueNumeroDocumento, NVARCHAR(20)).
/// </summary>
public sealed record NumeroDocumento
{
    private const int LongitudMaxima = 20;

    public string Valor { get; }

    private NumeroDocumento(string valor) => Valor = valor;

    public static NumeroDocumento Crear(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new CampoRequeridoException("NumeroDocumento");

        var limpio = valor.Trim().ToUpperInvariant();

        if (limpio.Length > LongitudMaxima)
            throw new LongitudExcedidaException("NumeroDocumento", LongitudMaxima);

        return new NumeroDocumento(limpio);
    }

    public override string ToString() => Valor;
}
