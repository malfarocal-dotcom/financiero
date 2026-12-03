namespace PrestamosFinancieros.Aplicacion.Resultados;

public record ResultadoOperacion(bool EsExitoso, string Mensaje, string? Codigo = null)
{
    public static ResultadoOperacion Exitoso(string mensaje) => new(true, mensaje);
    public static ResultadoOperacion Error(string mensaje, string? codigo = null) => new(false, mensaje, codigo);
}

public sealed record ResultadoOperacion<T>(bool EsExitoso, string Mensaje, T? Datos, string? Codigo = null)
    : ResultadoOperacion(EsExitoso, Mensaje, Codigo)
{
    public static ResultadoOperacion<T> Exitoso(T datos, string mensaje = "") => new(true, mensaje, datos);
    public new static ResultadoOperacion<T> Error(string mensaje, string? codigo = null) => new(false, mensaje, default, codigo);
}
