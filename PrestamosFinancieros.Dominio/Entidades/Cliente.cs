using PrestamosFinancieros.Dominio.Enums;
using PrestamosFinancieros.Dominio.Excepciones;
using PrestamosFinancieros.Dominio.ObjetosValor;

namespace PrestamosFinancieros.Dominio.Entidades;

/// <summary>
/// Raíz del agregado Cliente. Los datos de identidad pertenecen a <c>Personas</c>
/// y los datos crediticios a <c>Clientes</c>, tal como está normalizada la BD.
/// </summary>
public class Cliente
{
    private const int LongitudMaximaObservaciones = 200;

    public ClienteId Id { get; private set; } = null!;
    public Persona Persona { get; private set; } = null!;
    public Ingresos Ingresos { get; private set; } = null!;
    public EstadoCivil EstadoCivil { get; private set; }
    public EstadoFinanciero EstadoFinanciero { get; private set; }
    public CondicionLaboral CondicionLaboral { get; private set; }
    public string? Observaciones { get; private set; }
    public EstadoCliente Estado { get; private set; }

    // Alias de lectura conservados para no acoplar las capas superiores al JOIN físico.
    public PersonaId PersonaId => Persona.Id;
    public TipoDocumentoId TipoDocumentoId => Persona.TipoDocumentoId;
    public string ApellidoPaterno => Persona.ApellidoPaterno;
    public string ApellidoMaterno => Persona.ApellidoMaterno;
    public string Nombres => Persona.Nombres;
    public Telefono Telefono => Persona.Telefono;
    public CorreoElectronico Correo => Persona.Correo;
    public NumeroDocumento NumeroDocumento => Persona.NumeroDocumento;
    public string Direccion => Persona.Direccion;
    public DateOnly FechaNacimiento => Persona.FechaNacimiento;
    public string ClienteID => Id.Valor;
    public string ClientePersonaID => Persona.Id.Valor;
    public string ClienteNumeroDocumento => Persona.NumeroDocumento.Valor;
    public string NombreCompleto => Persona.NombreCompleto;

    private Cliente() { }

    /// <summary>Crea cliente y persona, validando la mayoría de edad requerida por los SP.</summary>
    public static Cliente Crear(
        ClienteId id, Persona persona, decimal ingresos, EstadoCivil estadoCivil,
        EstadoFinanciero estadoFinanciero, CondicionLaboral condicionLaboral,
        string? observaciones = null)
    {
        ValidarMayorEdad(persona);
        ValidarObservaciones(observaciones);

        return new Cliente
        {
            Id = id ?? throw new ArgumentNullException(nameof(id)),
            Persona = persona ?? throw new ArgumentNullException(nameof(persona)),
            Ingresos = Ingresos.Crear(ingresos),
            EstadoCivil = estadoCivil,
            EstadoFinanciero = estadoFinanciero,
            CondicionLaboral = condicionLaboral,
            Observaciones = LimpiarOpcional(observaciones),
            Estado = EstadoCliente.Activo
        };
    }

    /// <summary>Reconstruye el agregado combinando el JOIN de Clientes y Personas.</summary>
    public static Cliente Reconstruir(
        ClienteId id, Persona persona, Ingresos ingresos, EstadoCivil estadoCivil,
        EstadoFinanciero estadoFinanciero, CondicionLaboral condicionLaboral,
        string? observaciones, EstadoCliente estado) => new()
    {
        Id = id,
        Persona = persona,
        Ingresos = ingresos,
        EstadoCivil = estadoCivil,
        EstadoFinanciero = estadoFinanciero,
        CondicionLaboral = condicionLaboral,
        Observaciones = LimpiarOpcional(observaciones),
        Estado = estado
    };

    /// <summary>Modifica simultáneamente los datos de Personas y Clientes.</summary>
    public void ActualizarDatos(
        TipoDocumentoId tipoDocumentoId, string apellidoPaterno, string apellidoMaterno,
        string nombres, string telefono, string correo, string direccion,
        string numeroDocumento, DateOnly fechaNacimiento, decimal ingresos,
        EstadoCivil estadoCivil, EstadoFinanciero estadoFinanciero,
        CondicionLaboral condicionLaboral, string? observaciones)
    {
        Persona.ActualizarDatos(tipoDocumentoId, apellidoPaterno, apellidoMaterno, nombres,
            telefono, correo, direccion, numeroDocumento, fechaNacimiento);
        ValidarMayorEdad(Persona);
        ValidarObservaciones(observaciones);

        Ingresos = Ingresos.Crear(ingresos);
        EstadoCivil = estadoCivil;
        EstadoFinanciero = estadoFinanciero;
        CondicionLaboral = condicionLaboral;
        Observaciones = LimpiarOpcional(observaciones);
    }

    /// <summary>Marca el agregado para la baja lógica ejecutada por spClientesEliminar.</summary>
    public void Desactivar() => Estado = EstadoCliente.Inactivo;

    private static void ValidarMayorEdad(Persona persona)
    {
        ArgumentNullException.ThrowIfNull(persona);
        if (!persona.EsMayorDeEdad(DateOnly.FromDateTime(DateTime.Today)))
            throw new ClienteMenorDeEdadException();
    }

    private static void ValidarObservaciones(string? observaciones)
    {
        if (!string.IsNullOrWhiteSpace(observaciones) && observaciones.Trim().Length > LongitudMaximaObservaciones)
            throw new LongitudExcedidaException("Observaciones", LongitudMaximaObservaciones);
    }

    private static string? LimpiarOpcional(string? valor) => string.IsNullOrWhiteSpace(valor) ? null : valor.Trim().ToUpperInvariant();
}
