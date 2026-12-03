namespace PrestamosFinancieros.Dominio.Entidades;

// Uso interno: nunca se envía el hash a modelos de vista ni respuestas HTTP.
public sealed record UsuarioAcceso(string Id, string Nombre, string ContraseniaHash, string Rol)
{
    public bool EsAnalistaCredito => TipoDocumento.Normalizar(Rol) is "analistadecredito" or "analistacredito";
}
