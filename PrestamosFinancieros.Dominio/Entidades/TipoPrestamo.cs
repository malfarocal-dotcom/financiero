using PrestamosFinancieros.Dominio.Excepciones;

namespace PrestamosFinancieros.Dominio.Entidades;

/// <summary>Política crediticia persistida en dbo.TiposPrestamos.</summary>
public sealed class TipoPrestamo
{
    public string Id { get; }
    public string Descripcion { get; }
    public decimal MontoMinimo { get; }
    public decimal MontoMaximo { get; }
    public decimal PlazoMinimo { get; }
    public decimal PlazoMaximo { get; }
    public decimal TeaMinima { get; }
    public decimal TeaMaxima { get; }
    public bool Activo { get; }

    public TipoPrestamo(string id, string descripcion, decimal montoMinimo, decimal montoMaximo,
        decimal plazoMinimo, decimal plazoMaximo, decimal teaMinima, decimal teaMaxima, bool activo)
    {
        Id = id.Trim();
        Descripcion = descripcion.Trim();
        MontoMinimo = montoMinimo;
        MontoMaximo = montoMaximo;
        PlazoMinimo = plazoMinimo;
        PlazoMaximo = plazoMaximo;
        TeaMinima = teaMinima;
        TeaMaxima = teaMaxima;
        Activo = activo;
    }

    /// <summary>Valida RN-04 y RN-05 de Registrar Préstamo.</summary>
    public void ValidarCondiciones(decimal monto, int plazo, decimal tea)
    {
        if (!Activo)
            throw new PrestamosDomainException("TIPO_PRESTAMO_INACTIVO", "El tipo de préstamo está inactivo.");
        if (monto < MontoMinimo || monto > MontoMaximo)
            throw new PrestamosDomainException("MONTO_FUERA_POLITICA", "El monto solicitado no se encuentra dentro de los límites del tipo de préstamo.");
        if (plazo < PlazoMinimo || plazo > PlazoMaximo)
            throw new PrestamosDomainException("PLAZO_FUERA_POLITICA", "El plazo no cumple las condiciones del tipo de préstamo.");
        if (tea < TeaMinima || tea > TeaMaxima)
            throw new PrestamosDomainException("TEA_FUERA_POLITICA", "La TEA no cumple las condiciones del tipo de préstamo.");
    }
}
