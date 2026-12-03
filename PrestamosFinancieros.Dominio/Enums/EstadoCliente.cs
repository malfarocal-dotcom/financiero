using PrestamosFinancieros.Dominio.Excepciones;

namespace PrestamosFinancieros.Dominio.Enums;

/// <summary>
/// Estado del cliente. Persistido en dbo.Clientes.ClienteEstado como 'A' (Activo) o 'I' (Inactivo)
/// (según ClienteEstadoCK).
/// </summary>
public enum EstadoCliente
{
    Activo,
    Inactivo
}

public static class EstadoClienteExtensions
{
    public static char ACodigo(this EstadoCliente estado) => estado switch
    {
        EstadoCliente.Activo => 'A',
        EstadoCliente.Inactivo => 'I',
        _ => throw new PrestamosDomainException("ESTADO_CLIENTE_INVALIDO", "Estado de cliente no reconocido.")
    };

    public static EstadoCliente DesdeCodigo(char codigo) => char.ToUpperInvariant(codigo) switch
    {
        'A' => EstadoCliente.Activo,
        'I' => EstadoCliente.Inactivo,
        _ => throw new PrestamosDomainException("ESTADO_CLIENTE_INVALIDO", $"Código de estado de cliente no reconocido: '{codigo}'.")
    };
}
