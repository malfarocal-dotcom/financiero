using PrestamosFinancieros.Dominio.Excepciones;

namespace PrestamosFinancieros.Dominio.ObjetosValor;

/// <summary>
/// Referencia a TiposDocumentos desde Personas.PersonaTipoDocumentoID (NCHAR(8)).
/// </summary>
public sealed record TipoDocumentoId
{
    private const int LongitudMaxima = 8;

    public string Valor { get; }

    private TipoDocumentoId(string valor) => Valor = valor;

    public static TipoDocumentoId Crear(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new CampoRequeridoException("TipoDocumentoID");

        var limpio = valor.Trim();

        if (limpio.Length > LongitudMaxima)
            throw new LongitudExcedidaException("TipoDocumentoID", LongitudMaxima);

        return new TipoDocumentoId(limpio);
    }

    public override string ToString() => Valor;
}
