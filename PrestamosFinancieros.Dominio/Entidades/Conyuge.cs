using PrestamosFinancieros.Dominio.Excepciones;
using PrestamosFinancieros.Dominio.ObjetosValor;

namespace PrestamosFinancieros.Dominio.Entidades;

/// <summary>Relación entre un cliente y la persona registrada como su cónyuge.</summary>
public sealed class Conyuge
{
    public ConyugeId Id { get; private set; } = null!;
    public ClienteId ClienteId { get; private set; } = null!;
    public Persona Persona { get; private set; } = null!;

    public string ConyugueID => Id.Valor;
    public string ConyugueClienteID => ClienteId.Valor;
    public string ConyuguePersonaID => Persona.Id.Valor;
    public string ConyugueNumeroDocumento => Persona.NumeroDocumento.Valor;

    private Conyuge() { }

    public static Conyuge Crear(ConyugeId id, ClienteId clienteId, Persona persona)
    {
        ValidarMayorEdad(persona);
        return new Conyuge { Id = id, ClienteId = clienteId, Persona = persona };
    }

    public static Conyuge Reconstruir(ConyugeId id, ClienteId clienteId, Persona persona) =>
        new() { Id = id, ClienteId = clienteId, Persona = persona };

    public void ActualizarDatos(ClienteId clienteId, TipoDocumentoId tipoDocumentoId,
        string apellidoPaterno, string apellidoMaterno, string nombres, string telefono,
        string correo, string direccion, string numeroDocumento, DateOnly fechaNacimiento)
    {
        Persona.ActualizarDatos(tipoDocumentoId, apellidoPaterno, apellidoMaterno, nombres,
            telefono, correo, direccion, numeroDocumento, fechaNacimiento);
        ValidarMayorEdad(Persona);
        ClienteId = clienteId;
    }

    private static void ValidarMayorEdad(Persona persona)
    {
        if (!persona.EsMayorDeEdad(DateOnly.FromDateTime(DateTime.Today)))
            throw new PrestamosDomainException("CONYUGE_MENOR_EDAD", "La persona registrada como cónyuge debe tener 18 años o más.");
    }
}
