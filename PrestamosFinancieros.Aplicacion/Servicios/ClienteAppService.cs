using Microsoft.Extensions.Logging;
using PrestamosFinancieros.Aplicacion.DTOs;
using PrestamosFinancieros.Aplicacion.Interfaces;
using PrestamosFinancieros.Aplicacion.Mapeos;
using PrestamosFinancieros.Aplicacion.Resultados;
using PrestamosFinancieros.Dominio.Enums;
using PrestamosFinancieros.Dominio.Entidades;
using PrestamosFinancieros.Dominio.Excepciones;
using PrestamosFinancieros.Dominio.ObjetosValor;
using PrestamosFinancieros.Dominio.Repositorios;
using PrestamosFinancieros.Dominio.Servicios;

namespace PrestamosFinancieros.Aplicacion.Servicios;

public sealed class ClienteAppService(IClienteDomainService dominio, IClienteRepository clientes,
    ITipoDocumentoRepository tipos, IConyugeRepository conyuges, IReferenciaPersonalRepository referencias,
    IConyugeDomainService servicioConyuge, IReferenciaPersonalDomainService servicioReferencia,
    ITransaccionNegocio transaccion, ILogger<ClienteAppService> logger) : IClienteAppService
{
    public Task<ResultadoOperacion<PaginaClientesDTO>> ListarClientesAsync(int pagina = 1, int cantidad = 20,
        CancellationToken cancellationToken = default) => EjecutarAsync(async () =>
    {
        // Evita también el desbordamiento del OFFSET entero del SP.
        if (pagina < 1 || cantidad is < 1 or > 100 || (long)pagina * cantidad > int.MaxValue - 100)
            throw new PrestamosDomainException("PAGINACION_INVALIDA", "La página debe ser positiva y la cantidad debe estar entre 1 y 100.");
        var lista = await clientes.ListarAsync(pagina, cantidad, cancellationToken);
        var haySiguiente = lista.Count == cantidad &&
            (await clientes.ListarAsync(pagina + 1, cantidad, cancellationToken)).Count > 0;
        return new PaginaClientesDTO(ClienteMapper.AListaDto(lista), pagina, cantidad, haySiguiente);
    }, "", cancellationToken);

    public Task<ResultadoOperacion<ClienteDTO>> ObtenerClienteAsync(string clienteId,
        CancellationToken cancellationToken = default) => EjecutarAsync(async () =>
        await CompletarFichaAsync(await dominio.ObtenerClienteObligatorioAsync(ClienteId.Crear(clienteId), cancellationToken), cancellationToken), "", cancellationToken);

    public Task<ResultadoOperacion<IReadOnlyList<TipoDocumentoDTO>>> ListarTiposDocumentoAsync(
        CancellationToken cancellationToken = default) => EjecutarAsync<IReadOnlyList<TipoDocumentoDTO>>(async () =>
        (await tipos.ListarActivosAsync(cancellationToken)).Where(t => t.EsAdmitido)
            .Select(t => new TipoDocumentoDTO(t.Id, t.Descripcion, t.LongitudMinima, t.LongitudMaxima, t.SoloNumeros)).ToList(), "", cancellationToken);

    public Task<ResultadoOperacion<ClienteDTO>> RegistrarClienteAsync(ClienteDTO dto,
        CancellationToken cancellationToken = default) => EjecutarAsync(async () =>
    {
        await ValidarAsync(dto, cancellationToken);
        return await transaccion.EjecutarAsync(async () =>
        {
        await ValidarRelacionesAsync(dto, null, cancellationToken);
        var c = await dominio.RegistrarClienteAsync(dto.TipoDocumentoId.Trim(), dto.ApellidoPaterno, dto.ApellidoMaterno,
            dto.Nombres, dto.Telefono, dto.Correo, dto.Ingresos, dto.NumeroDocumento.Trim(), dto.Direccion,
            dto.FechaNacimiento, dto.EstadoCivil, EstadoFinanciero.EnRevision, dto.CondicionLaboral,
            dto.Observaciones, cancellationToken);
        await GuardarRelacionesAsync(c.Id.Valor, dto, cancellationToken);
        return await CompletarFichaAsync(c, cancellationToken);
        }, cancellationToken);
    }, "Cliente registrado correctamente.", cancellationToken);

    public Task<ResultadoOperacion<ClienteDTO>> ActualizarClienteAsync(ClienteDTO dto,
        CancellationToken cancellationToken = default) => EjecutarAsync(async () =>
    {
        var id = ClienteId.Crear(dto.ClienteId);
        await ValidarAsync(dto, cancellationToken);
        return await transaccion.EjecutarAsync(async () =>
        {
        await ValidarRelacionesAsync(dto, id, cancellationToken);
        var c = await dominio.ActualizarClienteAsync(id, dto.TipoDocumentoId.Trim(), dto.ApellidoPaterno,
            dto.ApellidoMaterno, dto.Nombres, dto.Telefono, dto.Correo, dto.Ingresos, dto.NumeroDocumento.Trim(),
            dto.Direccion, dto.FechaNacimiento, dto.EstadoCivil, dto.EstadoFinanciero, dto.CondicionLaboral,
            dto.Observaciones, cancellationToken);
        await GuardarRelacionesAsync(c.Id.Valor, dto, cancellationToken);
        return await CompletarFichaAsync(c, cancellationToken);
        }, cancellationToken);
    }, "Cliente actualizado correctamente.", cancellationToken);

    public async Task<ResultadoOperacion> DesactivarClienteAsync(string clienteId, CancellationToken cancellationToken = default) =>
        await EjecutarAsync(async () =>
        {
            await transaccion.EjecutarAsync(async () =>
            {
                await dominio.DesactivarClienteAsync(ClienteId.Crear(clienteId), cancellationToken);
                return true;
            }, cancellationToken);
            return true;
        }, "Cliente desactivado correctamente.", cancellationToken);

    private async Task<ClienteDTO> CompletarFichaAsync(Cliente cliente, CancellationToken ct)
    {
        var dto = ClienteMapper.ADto(cliente);
        var conyuge = await conyuges.ObtenerPorClienteIdAsync(cliente.Id, ct);
        dto.Conyuge = conyuge is null ? null : PersonaDto(conyuge.Persona, conyuge.Id.Valor);
        dto.Referencias = (await referencias.ListarPorClienteIdAsync(cliente.Id, ct)).Select(r =>
        {
            var persona = PersonaDto(r.Persona, r.Id.Valor);
            persona.Parentesco = r.Parentesco;
            persona.Descripcion = r.Descripcion;
            return persona;
        }).ToList();
        return dto;
    }

    private static PersonaRelacionadaDTO PersonaDto(Persona p, string id) => new()
    {
        Id = id, TipoDocumentoId = p.TipoDocumentoId.Valor, NumeroDocumento = p.NumeroDocumento.Valor,
        ApellidoPaterno = p.ApellidoPaterno, ApellidoMaterno = p.ApellidoMaterno, Nombres = p.Nombres,
        Telefono = p.Telefono.Numero, Correo = p.Correo.Valor, Direccion = p.Direccion,
        FechaNacimiento = p.FechaNacimiento
    };

    private async Task ValidarRelacionesAsync(ClienteDTO dto, ClienteId? clienteId, CancellationToken ct)
    {
        var documentos = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { dto.NumeroDocumento.Trim() };
        var identificadores = new HashSet<string>(StringComparer.Ordinal);
        foreach (var p in dto.Referencias.Prepend(dto.Conyuge).OfType<PersonaRelacionadaDTO>())
        {
            if (p.FechaNacimiento == default)
                throw new PrestamosDomainException("FECHA_INVALIDA", "Ingresa una fecha de nacimiento válida para cada persona.");
            await ValidarDocumentoAsync(p.TipoDocumentoId, p.NumeroDocumento, ct);
            if (!documentos.Add(p.NumeroDocumento.Trim()))
                throw new PrestamosDomainException("DOCUMENTO_REPETIDO_FICHA", "Cada persona de la ficha debe tener un documento diferente.");
            if (!string.IsNullOrWhiteSpace(p.Id) && (clienteId is null || !identificadores.Add(p.Id)))
                throw new PrestamosDomainException("RELACION_INVALIDA", "Los datos relacionados no corresponden al cliente.");
            var persona = Persona.Crear(PersonaId.Crear("PER00001"), TipoDocumentoId.Crear(p.TipoDocumentoId),
                p.ApellidoPaterno, p.ApellidoMaterno, p.Nombres, p.Telefono, p.Correo,
                p.Direccion, p.NumeroDocumento, p.FechaNacimiento);
            if (ReferenceEquals(p, dto.Conyuge))
            {
                _ = Conyuge.Crear(ConyugeId.Crear("CON00001"), clienteId ?? ClienteId.Crear("CLI00001"), persona);
                if (!string.IsNullOrWhiteSpace(p.Id) &&
                    (await conyuges.ObtenerPorIdAsync(ConyugeId.Crear(p.Id), ct))?.ClienteId != clienteId)
                    throw new PrestamosDomainException("RELACION_INVALIDA", "El cónyuge no pertenece al cliente.");
            }
            else
            {
                _ = ReferenciaPersonal.Crear(ReferenciaPersonalId.Crear("REF00001"), clienteId ?? ClienteId.Crear("CLI00001"),
                    persona, p.Parentesco, p.Descripcion);
                if (!string.IsNullOrWhiteSpace(p.Id) &&
                    (await referencias.ObtenerPorIdAsync(ReferenciaPersonalId.Crear(p.Id), ct))?.ClienteId != clienteId)
                    throw new PrestamosDomainException("RELACION_INVALIDA", "La referencia personal no pertenece al cliente.");
            }
        }
    }

    private async Task GuardarRelacionesAsync(string clienteId, ClienteDTO dto, CancellationToken ct)
    {
        if (dto.Conyuge is { } c)
        {
            if (string.IsNullOrWhiteSpace(c.Id))
                await servicioConyuge.RegistrarAsync(clienteId, c.TipoDocumentoId.Trim(), c.ApellidoPaterno,
                    c.ApellidoMaterno, c.Nombres, c.Telefono, c.Correo, c.Direccion, c.NumeroDocumento.Trim(), c.FechaNacimiento, ct);
            else
                await servicioConyuge.ActualizarAsync(c.Id, clienteId, c.TipoDocumentoId.Trim(), c.ApellidoPaterno,
                    c.ApellidoMaterno, c.Nombres, c.Telefono, c.Correo, c.Direccion, c.NumeroDocumento.Trim(), c.FechaNacimiento, ct);
        }
        foreach (var r in dto.Referencias)
        {
            if (string.IsNullOrWhiteSpace(r.Id))
                await servicioReferencia.RegistrarAsync(clienteId, r.TipoDocumentoId.Trim(), r.ApellidoPaterno,
                    r.ApellidoMaterno, r.Nombres, r.Telefono, r.Correo, r.Direccion, r.NumeroDocumento.Trim(),
                    r.FechaNacimiento, r.Parentesco, r.Descripcion, ct);
            else
                await servicioReferencia.ActualizarAsync(r.Id, clienteId, r.TipoDocumentoId.Trim(), r.ApellidoPaterno,
                    r.ApellidoMaterno, r.Nombres, r.Telefono, r.Correo, r.Direccion, r.NumeroDocumento.Trim(),
                    r.FechaNacimiento, r.Parentesco, r.Descripcion, ct);
        }
    }

    private async Task ValidarAsync(ClienteDTO dto, CancellationToken cancellationToken)
    {
        if (!Enum.IsDefined(dto.EstadoCivil) || !Enum.IsDefined(dto.EstadoFinanciero) || !Enum.IsDefined(dto.CondicionLaboral))
            throw new PrestamosDomainException("SELECCION_INVALIDA", "Selecciona valores válidos de estado civil, financiero y condición laboral.");
        if (dto.FechaNacimiento == default || dto.FechaNacimiento > DateOnly.FromDateTime(DateTime.Today))
            throw new PrestamosDomainException("FECHA_INVALIDA", "Ingresa una fecha de nacimiento válida.");
        await ValidarDocumentoAsync(dto.TipoDocumentoId, dto.NumeroDocumento, cancellationToken);
    }

    private async Task ValidarDocumentoAsync(string tipoDocumentoId, string numeroDocumento, CancellationToken cancellationToken)
    {
        var tipo = (await tipos.ListarActivosAsync(cancellationToken))
            .FirstOrDefault(t => t.Id == tipoDocumentoId?.Trim() && t.EsAdmitido);
        if (tipo is null)
            throw new PrestamosDomainException("TIPO_DOCUMENTO_INVALIDO", "Selecciona DNI, pasaporte o carnet de extranjería activo.");
        tipo.ValidarNumero(numeroDocumento);
    }

    private async Task<ResultadoOperacion<T>> EjecutarAsync<T>(Func<Task<T>> accion, string mensaje,
        CancellationToken cancellationToken)
    {
        try { return ResultadoOperacion<T>.Exitoso(await accion(), mensaje); }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { throw; }
        catch (PrestamosDomainException ex) { return ResultadoOperacion<T>.Error(ex.Message, ex.Codigo); }
        catch (Exception ex)
        {
            logger.LogError(ex, "No se pudo completar una operación de clientes.");
            return ResultadoOperacion<T>.Error("No se pudo completar la operación. Inténtalo nuevamente.", "ERROR_GUARDADO");
        }
    }
}
