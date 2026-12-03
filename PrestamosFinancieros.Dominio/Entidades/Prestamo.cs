using PrestamosFinancieros.Dominio.Enums;
using PrestamosFinancieros.Dominio.Excepciones;
using PrestamosFinancieros.Dominio.ObjetosValor;

namespace PrestamosFinancieros.Dominio.Entidades;

/// <summary>Raíz del agregado Préstamo alineada con dbo.Prestamos y sus SP.</summary>
public class Prestamo
{
    private const int LongitudId = 8;
    private const int LongitudMaximaTextoOpcional = 50;

    public PrestamoId Id { get; private set; } = null!;
    public string EmpleadoId { get; private set; } = null!;
    public ClienteId ClienteId { get; private set; } = null!;
    public string TipoPrestamoId { get; private set; } = null!;
    public decimal MontoSolicitado { get; private set; }
    public int PlazoCuotas { get; private set; }
    public decimal Tea { get; private set; }
    public string ModalidadPagoId { get; private set; } = null!;
    public DateOnly FechaDesembolso { get; private set; }
    public string MonedaId { get; private set; } = null!;
    public string? Destino { get; private set; }
    public string? Garantia { get; private set; }
    public string? Observaciones { get; private set; }
    public EstadoPrestamo Estado { get; private set; }
    public DateTime FechaRegistro { get; private set; }

    // Alias compatibles con el contrato DAO existente.
    public string PrestamoID => Id.Valor;
    public string PrestamoEmpleadoID => EmpleadoId;
    public string PrestamoClienteID => ClienteId.Valor;
    public string PrestamoTipoPrestamoID => TipoPrestamoId;
    public decimal PrestamoMontoSolicitado => MontoSolicitado;
    public int PrestamoPlazoCuotas => PlazoCuotas;
    public decimal PrestamoTEA => Tea;
    public string PrestamoModalidadPago => ModalidadPagoId;
    public DateTime PrestamoFechaDesembolso => FechaDesembolso.ToDateTime(TimeOnly.MinValue);
    public string PrestamoMoneda => MonedaId;
    public string? PrestamoDestino => Destino;
    public string? PrestamoGarantia => Garantia;
    public string PrestamoEstado => Estado.ACodigo().ToString();
    public DateTime PrestamoFechaRegistro => FechaRegistro;
    public bool EstaVigente => Estado == EstadoPrestamo.Activo;
    public bool ImpideNuevoPrestamo => Estado is EstadoPrestamo.Moroso or EstadoPrestamo.Incumplimiento;

    private Prestamo() { }

    /// <summary>Crea un préstamo y aplica las validaciones independientes de los catálogos.</summary>
    public static Prestamo Crear(
        PrestamoId id, string empleadoId, ClienteId clienteId, string tipoPrestamoId,
        decimal montoSolicitado, int plazoCuotas, decimal tea, string modalidadPagoId,
        DateOnly fechaDesembolso, string monedaId, string? destino = null, string? garantia = null, string? observaciones = null)
    {
        ValidarDatos(empleadoId, tipoPrestamoId, montoSolicitado, plazoCuotas, tea,
            modalidadPagoId, monedaId, destino, garantia);
        if (fechaDesembolso == default) throw new CampoRequeridoException("Fecha de desembolso");
        if (observaciones?.Trim().Length > 200) throw new LongitudExcedidaException("Observaciones", 200);

        return new Prestamo
        {
            Id = id ?? throw new ArgumentNullException(nameof(id)),
            EmpleadoId = empleadoId.Trim(),
            ClienteId = clienteId ?? throw new ArgumentNullException(nameof(clienteId)),
            TipoPrestamoId = tipoPrestamoId.Trim(),
            MontoSolicitado = Math.Round(montoSolicitado, 2),
            PlazoCuotas = plazoCuotas,
            Tea = tea,
            ModalidadPagoId = modalidadPagoId.Trim(),
            FechaDesembolso = fechaDesembolso,
            MonedaId = monedaId.Trim(),
            Destino = LimpiarOpcional(destino),
            Garantia = LimpiarOpcional(garantia),
        Observaciones = LimpiarOpcional(observaciones),
            Estado = EstadoPrestamo.Activo,
            FechaRegistro = DateTime.Now
        };
    }

    /// <summary>Reconstruye un préstamo obtenido por spPrestamosListar/PorID.</summary>
    public static Prestamo Reconstruir(
        PrestamoId id, string empleadoId, ClienteId clienteId, string tipoPrestamoId,
        decimal montoSolicitado, int plazoCuotas, decimal tea, string modalidadPagoId,
        DateOnly fechaDesembolso, string monedaId, string? destino, string? garantia,
        EstadoPrestamo estado, DateTime fechaRegistro, string? observaciones = null) => new()
    {
        Id = id,
        EmpleadoId = empleadoId,
        ClienteId = clienteId,
        TipoPrestamoId = tipoPrestamoId,
        MontoSolicitado = montoSolicitado,
        PlazoCuotas = plazoCuotas,
        Tea = tea,
        ModalidadPagoId = modalidadPagoId,
        FechaDesembolso = fechaDesembolso,
        MonedaId = monedaId,
        Destino = LimpiarOpcional(destino),
        Garantia = LimpiarOpcional(garantia),
            Observaciones = LimpiarOpcional(observaciones),
        Estado = estado,
        FechaRegistro = fechaRegistro
    };

    private static void ValidarDatos(
        string empleadoId, string tipoPrestamoId, decimal montoSolicitado, int plazoCuotas,
        decimal tea, string modalidadPagoId, string monedaId, string? destino, string? garantia)
    {
        ValidarId(empleadoId, "EmpleadoID");
        ValidarId(tipoPrestamoId, "TipoPrestamoID");
        ValidarId(modalidadPagoId, "ModalidadPagoID");
        ValidarId(monedaId, "MonedaID");
        if (montoSolicitado <= 0 || montoSolicitado > 9_999_999_999.99m)
            throw new PrestamosDomainException("MONTO_PRESTAMO_INVALIDO", "El monto solicitado debe ser mayor a cero y caber en DECIMAL(12,2).");
        if (decimal.Round(montoSolicitado, 2) != montoSolicitado)
            throw new PrestamosDomainException("MONTO_PRESTAMO_INVALIDO", "El monto solicitado admite hasta dos decimales.");
        if (plazoCuotas <= 0)
            throw new PrestamosDomainException("PLAZO_PRESTAMO_INVALIDO", "El número de cuotas debe ser mayor a cero.");
        if (tea < 0 || tea > 99.99999999m)
            throw new PrestamosDomainException("TEA_INVALIDA", "La TEA no puede ser negativa y debe caber en DECIMAL(10,8).");
        if (decimal.Round(tea, 8) != tea)
            throw new PrestamosDomainException("TEA_INVALIDA", "La TEA en porcentaje admite hasta seis decimales.");
        ValidarOpcional(destino, "Destino");
        ValidarOpcional(garantia, "Garantia");
    }

    private static void ValidarId(string? valor, string campo)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new CampoRequeridoException(campo);
        if (valor.Trim().Length != LongitudId)
            throw new CodigoInvalidoException(campo, "8 caracteres");
    }

    private static void ValidarOpcional(string? valor, string campo)
    {
        if (!string.IsNullOrWhiteSpace(valor) && valor.Trim().Length > LongitudMaximaTextoOpcional)
            throw new LongitudExcedidaException(campo, LongitudMaximaTextoOpcional);
    }

    private static string? LimpiarOpcional(string? valor) => string.IsNullOrWhiteSpace(valor) ? null : valor.Trim().ToUpperInvariant();
}
