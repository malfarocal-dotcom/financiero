using System.Globalization;
using System.Text;
using PrestamosFinancieros.Dominio.Excepciones;
using PrestamosFinancieros.Dominio.ObjetosValor;

namespace PrestamosFinancieros.Dominio.Entidades;

public sealed record TipoDocumento(string Id, string Descripcion, string Longitud)
{
    public bool SoloNumeros => Normalizar(Descripcion) is "dni" or "documentonacionaldeidentidad";
    public int LongitudMaxima => SoloNumeros ? 8
        : int.TryParse(Longitud, out var longitud) && longitud is > 0 and <= 20 ? longitud : 20;
    public int LongitudMinima => SoloNumeros ||
        (int.TryParse(Longitud, out var longitud) && longitud is > 0 and <= 20) ? LongitudMaxima : 1;

    public bool EsAdmitido => Normalizar(Descripcion) is "dni" or "documentonacionaldeidentidad"
        or "pasaporte" or "carnetdeextranjeria" or "carnedeextranjeria";

    /// <summary>Aplica la longitud del catálogo y exige exactamente ocho dígitos para DNI.</summary>
    public void ValidarNumero(string numeroDocumento)
    {
        var numero = NumeroDocumento.Crear(numeroDocumento).Valor;
        if (numero.Length < LongitudMinima || numero.Length > LongitudMaxima)
            throw new PrestamosDomainException("DOCUMENTO_INVALIDO", LongitudMinima == LongitudMaxima
                ? $"El documento {Descripcion} debe tener {LongitudMaxima} caracteres."
                : $"El documento {Descripcion} debe tener entre {LongitudMinima} y {LongitudMaxima} caracteres.");
        if (SoloNumeros && numero.Any(c => c is < '0' or > '9'))
            throw new PrestamosDomainException("DOCUMENTO_INVALIDO", "El DNI debe contener 8 dígitos.");
    }

    public static string Normalizar(string texto) => new(texto.Normalize(NormalizationForm.FormD)
        .Where(c => char.IsLetterOrDigit(c) && CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
        .Select(char.ToLowerInvariant).ToArray());
}
