using PrestamosFinancieros.Dominio.Excepciones;
using PrestamosFinancieros.Dominio.ObjetosValor;

namespace PrestamosFinancieros.Dominio.Entidades;

/// <summary>
/// Datos personales compartidos por clientes, cónyuges y referencias personales.
/// Esta entidad refleja exactamente la tabla <c>Personas</c>.
/// </summary>
public class Persona
{
    private const int LongitudMaximaNombre = 50;
    private const int LongitudMaximaDireccion = 50;

    public PersonaId Id { get; private set; } = null!;
    public TipoDocumentoId TipoDocumentoId { get; private set; } = null!;
    public string ApellidoPaterno { get; private set; } = null!;
    public string ApellidoMaterno { get; private set; } = null!;
    public string Nombres { get; private set; } = null!;
    public Telefono Telefono { get; private set; } = null!;
    public CorreoElectronico Correo { get; private set; } = null!;
    public string Direccion { get; private set; } = null!;
    public NumeroDocumento NumeroDocumento { get; private set; } = null!;
    public DateOnly FechaNacimiento { get; private set; }

    public string NombreCompleto => $"{Nombres} {ApellidoPaterno} {ApellidoMaterno}".Trim();

    private Persona() { }

    /// <summary>Crea datos personales nuevos aplicando las restricciones de longitud de la BD.</summary>
    public static Persona Crear(
        PersonaId id, TipoDocumentoId tipoDocumentoId, string apellidoPaterno,
        string apellidoMaterno, string nombres, string telefono, string correo,
        string direccion, string numeroDocumento, DateOnly fechaNacimiento)
    {
        ValidarTexto(apellidoPaterno, "ApellidoPaterno", LongitudMaximaNombre);
        ValidarTexto(apellidoMaterno, "ApellidoMaterno", LongitudMaximaNombre);
        ValidarTexto(nombres, "Nombres", LongitudMaximaNombre);
        ValidarTexto(direccion, "Direccion", LongitudMaximaDireccion);

        return new Persona
        {
            Id = id ?? throw new ArgumentNullException(nameof(id)),
            TipoDocumentoId = tipoDocumentoId ?? throw new ArgumentNullException(nameof(tipoDocumentoId)),
            ApellidoPaterno = apellidoPaterno.Trim().ToUpperInvariant(),
            ApellidoMaterno = apellidoMaterno.Trim().ToUpperInvariant(),
            Nombres = nombres.Trim().ToUpperInvariant(),
            Telefono = Telefono.Crear(telefono),
            Correo = CorreoElectronico.Crear(correo),
            Direccion = direccion.Trim().ToUpperInvariant(),
            NumeroDocumento = NumeroDocumento.Crear(numeroDocumento),
            FechaNacimiento = fechaNacimiento
        };
    }

    /// <summary>Reconstruye la entidad desde una fila ya validada por SQL Server.</summary>
    public static Persona Reconstruir(
        PersonaId id, TipoDocumentoId tipoDocumentoId, string apellidoPaterno,
        string apellidoMaterno, string nombres, Telefono telefono,
        CorreoElectronico correo, string direccion, NumeroDocumento numeroDocumento,
        DateOnly fechaNacimiento) => new()
    {
        Id = id,
        TipoDocumentoId = tipoDocumentoId,
        ApellidoPaterno = apellidoPaterno,
        ApellidoMaterno = apellidoMaterno,
        Nombres = nombres,
        Telefono = telefono,
        Correo = correo,
        Direccion = direccion,
        NumeroDocumento = numeroDocumento,
        FechaNacimiento = fechaNacimiento
    };

    /// <summary>Actualiza los campos que acepta <c>spPersonasModificar</c>.</summary>
    public void ActualizarDatos(
        TipoDocumentoId tipoDocumentoId, string apellidoPaterno, string apellidoMaterno,
        string nombres, string telefono, string correo, string direccion,
        string numeroDocumento, DateOnly fechaNacimiento)
    {
        ValidarTexto(apellidoPaterno, "ApellidoPaterno", LongitudMaximaNombre);
        ValidarTexto(apellidoMaterno, "ApellidoMaterno", LongitudMaximaNombre);
        ValidarTexto(nombres, "Nombres", LongitudMaximaNombre);
        ValidarTexto(direccion, "Direccion", LongitudMaximaDireccion);

        TipoDocumentoId = tipoDocumentoId ?? throw new ArgumentNullException(nameof(tipoDocumentoId));
        ApellidoPaterno = apellidoPaterno.Trim().ToUpperInvariant();
        ApellidoMaterno = apellidoMaterno.Trim().ToUpperInvariant();
        Nombres = nombres.Trim().ToUpperInvariant();
        Telefono = Telefono.Crear(telefono);
        Correo = CorreoElectronico.Crear(correo);
        Direccion = direccion.Trim().ToUpperInvariant();
        NumeroDocumento = NumeroDocumento.Crear(numeroDocumento);
        FechaNacimiento = fechaNacimiento;
    }

    /// <summary>Evalúa la mayoría de edad igual que DATEADD(YEAR, 18, fecha) del SP.</summary>
    public bool EsMayorDeEdad(DateOnly fechaReferencia) => FechaNacimiento.AddYears(18) <= fechaReferencia;

    private static void ValidarTexto(string? valor, string campo, int longitudMaxima)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new CampoRequeridoException(campo);
        if (valor.Trim().Length > longitudMaxima)
            throw new LongitudExcedidaException(campo, longitudMaxima);
    }
}
