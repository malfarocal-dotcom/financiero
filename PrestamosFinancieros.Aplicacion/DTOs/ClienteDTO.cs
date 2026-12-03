using PrestamosFinancieros.Dominio.Enums;

namespace PrestamosFinancieros.Aplicacion.DTOs;

public sealed class ClienteDTO
{
    public string? ClienteId { get; set; }
    public string TipoDocumentoId { get; set; } = "";
    public string NumeroDocumento { get; set; } = "";
    public string ApellidoPaterno { get; set; } = "";
    public string ApellidoMaterno { get; set; } = "";
    public string Nombres { get; set; } = "";
    public DateOnly FechaNacimiento { get; set; }
    public EstadoCivil EstadoCivil { get; set; }
    public string Direccion { get; set; } = "";
    public string Telefono { get; set; } = "";
    public string Correo { get; set; } = "";
    public CondicionLaboral CondicionLaboral { get; set; }
    public decimal Ingresos { get; set; }
    public EstadoFinanciero EstadoFinanciero { get; set; } = EstadoFinanciero.EnRevision;
    public string? Observaciones { get; set; }
    public PersonaRelacionadaDTO? Conyuge { get; set; }
    public List<PersonaRelacionadaDTO> Referencias { get; set; } = [];
    public EstadoCliente Estado { get; set; }
    public string NombreCompleto => $"{Nombres} {ApellidoPaterno} {ApellidoMaterno}".Trim();
}

public sealed record PaginaClientesDTO(IReadOnlyList<ClienteDTO> Clientes, int Pagina, int Cantidad, bool HaySiguiente);
public sealed record TipoDocumentoDTO(string Id, string Descripcion, int LongitudMinima, int LongitudMaxima, bool SoloNumeros);

public sealed class PersonaRelacionadaDTO
{
    public string? Id { get; set; }
    public string TipoDocumentoId { get; set; } = "";
    public string NumeroDocumento { get; set; } = "";
    public string ApellidoPaterno { get; set; } = "";
    public string ApellidoMaterno { get; set; } = "";
    public string Nombres { get; set; } = "";
    public DateOnly FechaNacimiento { get; set; }
    public string Direccion { get; set; } = "";
    public string Telefono { get; set; } = "";
    public string Correo { get; set; } = "";
    public string Parentesco { get; set; } = "";
    public string Descripcion { get; set; } = "";
}
