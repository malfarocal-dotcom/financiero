namespace PrestamosFinancieros.Dominio.Repositorios;

/// <summary>
/// Puerto para obtener el siguiente número correlativo al generar un nuevo código
/// (PersonaId, ClienteId, PréstamoId y entidades opcionales).
/// </summary>
public interface ISecuenciaCorrelativa
{
    /// <param name="prefijoEntidad">Ej. "PER", "CLI", "PRE", "CON" o "REF".</param>
    Task<int> ObtenerSiguienteAsync(string prefijoEntidad, CancellationToken cancellationToken = default);
}
