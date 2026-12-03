using PrestamosFinancieros.Dominio.Excepciones;
using PrestamosFinancieros.Dominio.ObjetosValor;

namespace PrestamosFinancieros.Dominio.Entidades;

/// <summary>Referencia personal normalizada mediante su vínculo con Personas.</summary>
public sealed class ReferenciaPersonal
{
    private const int LongitudMaximaParentesco = 20;
    private const int LongitudMaximaDescripcion = 50;

    public ReferenciaPersonalId Id { get; private set; } = null!;
    public ClienteId ClienteId { get; private set; } = null!;
    public Persona Persona { get; private set; } = null!;
    public string Parentesco { get; private set; } = null!;
    public string Descripcion { get; private set; } = null!;

    public string ReferenciaID => Id.Valor;
    public string ReferenciaClienteID => ClienteId.Valor;
    public string ReferenciaPersonaID => Persona.Id.Valor;
    public string ReferenciaNumeroDocumento => Persona.NumeroDocumento.Valor;

    private ReferenciaPersonal() { }

    public static ReferenciaPersonal Crear(ReferenciaPersonalId id, ClienteId clienteId,
        Persona persona, string parentesco, string descripcion)
    {
        Validar(persona, parentesco, descripcion);
        return new ReferenciaPersonal
        {
            Id = id,
            ClienteId = clienteId,
            Persona = persona,
            Parentesco = parentesco.Trim().ToUpperInvariant(),
            Descripcion = descripcion.Trim().ToUpperInvariant()
        };
    }

    public static ReferenciaPersonal Reconstruir(ReferenciaPersonalId id, ClienteId clienteId,
        Persona persona, string parentesco, string descripcion) => new()
    {
        Id = id,
        ClienteId = clienteId,
        Persona = persona,
        Parentesco = parentesco,
        Descripcion = descripcion
    };

    public void ActualizarDatos(ClienteId clienteId, TipoDocumentoId tipoDocumentoId,
        string apellidoPaterno, string apellidoMaterno, string nombres, string telefono,
        string correo, string direccion, string numeroDocumento, DateOnly fechaNacimiento,
        string parentesco, string descripcion)
    {
        Persona.ActualizarDatos(tipoDocumentoId, apellidoPaterno, apellidoMaterno, nombres,
            telefono, correo, direccion, numeroDocumento, fechaNacimiento);
        Validar(Persona, parentesco, descripcion);
        ClienteId = clienteId;
        Parentesco = parentesco.Trim().ToUpperInvariant();
        Descripcion = descripcion.Trim().ToUpperInvariant();
    }

    private static void Validar(Persona persona, string parentesco, string descripcion)
    {
        if (!persona.EsMayorDeEdad(DateOnly.FromDateTime(DateTime.Today)))
            throw new PrestamosDomainException("REFERENCIA_MENOR_EDAD", "La referencia personal debe tener 18 años o más.");
        ValidarTexto(parentesco, "Parentesco", LongitudMaximaParentesco);
        ValidarTexto(descripcion, "Descripcion", LongitudMaximaDescripcion);
    }

    private static void ValidarTexto(string? valor, string campo, int maximo)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new CampoRequeridoException(campo);
        if (valor.Trim().Length > maximo)
            throw new LongitudExcedidaException(campo, maximo);
    }
}
