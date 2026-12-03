using PrestamosFinancieros.Aplicacion.DTOs;
using PrestamosFinancieros.Dominio.Entidades;

namespace PrestamosFinancieros.Aplicacion.Mapeos;

public static class ClienteMapper
{
    public static ClienteDTO ADto(Cliente c) => new()
    {
        ClienteId = c.Id.Valor, TipoDocumentoId = c.TipoDocumentoId.Valor,
        NumeroDocumento = c.NumeroDocumento.Valor, ApellidoPaterno = c.ApellidoPaterno,
        ApellidoMaterno = c.ApellidoMaterno, Nombres = c.Nombres, FechaNacimiento = c.FechaNacimiento,
        EstadoCivil = c.EstadoCivil, Direccion = c.Direccion, Telefono = c.Telefono.Numero,
        Correo = c.Correo.Valor, CondicionLaboral = c.CondicionLaboral, Ingresos = c.Ingresos.Valor,
        EstadoFinanciero = c.EstadoFinanciero, Observaciones = c.Observaciones, Estado = c.Estado
    };

    public static IReadOnlyList<ClienteDTO> AListaDto(IEnumerable<Cliente> clientes) => clientes.Select(ADto).ToList();
}
