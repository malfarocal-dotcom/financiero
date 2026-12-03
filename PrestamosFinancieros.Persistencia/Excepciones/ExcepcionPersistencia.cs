namespace PrestamosFinancieros.Persistencia.Excepciones;

/// <summary>
/// Excepción lanzada al ocurrir un error durante las operaciones de persistencia o acceso a la base de datos.
/// </summary>
public class ExcepcionPersistencia : Exception
{
    public int? CodigoError { get; }

    /// <summary>
    /// Indica si el error se originó por un RAISERROR en SQL Server (código 50000, reglas de validación de negocio).
    /// </summary>
    public bool EsErrorValidacion => CodigoError == 50000;

    /// <summary>
    /// Indica si el error es por clave duplicada o índice único violado (códigos 2601 o 2627).
    /// </summary>
    public bool EsRegistroDuplicado => CodigoError is 2601 or 2627;

    /// <summary>
    /// Indica si el error es por violación de clave foránea (código 547).
    /// </summary>
    public bool EsViolacionClaveForanea => CodigoError == 547;

    public ExcepcionPersistencia() { }

    public ExcepcionPersistencia(string mensaje) : base(mensaje) { }

    public ExcepcionPersistencia(string mensaje, int codigoError) : base(mensaje)
    {
        CodigoError = codigoError;
    }

    public ExcepcionPersistencia(string mensaje, Exception innerException) : base(mensaje, innerException) { }

    public ExcepcionPersistencia(string mensaje, int codigoError, Exception innerException)
        : base(mensaje, innerException)
    {
        CodigoError = codigoError;
    }
}
