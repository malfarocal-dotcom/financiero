namespace PrestamosFinancieros.Dominio.Excepciones;

/// <summary>
/// Excepción base para toda violación de reglas de negocio del sistema financiero.
/// </summary>
public class PrestamosDomainException : Exception
{
    public string Codigo { get; }

    public PrestamosDomainException(string codigo, string mensaje) : base(mensaje)
    {
        Codigo = codigo;
    }
}

// ---------- Validaciones genéricas reutilizables ----------

/// <summary>Un campo obligatorio llegó vacío o nulo.</summary>
public sealed class CampoRequeridoException : PrestamosDomainException
{
    public CampoRequeridoException(string campo)
        : base("CAMPO_REQUERIDO", $"El campo '{campo}' es obligatorio.") { }
}

/// <summary>Un campo de texto excede la longitud máxima permitida por su columna.</summary>
public sealed class LongitudExcedidaException : PrestamosDomainException
{
    public LongitudExcedidaException(string campo, int maximo)
        : base("LONGITUD_EXCEDIDA", $"El campo '{campo}' no puede exceder {maximo} caracteres.") { }
}

/// <summary>Un código con formato fijo (ClienteID, ConyugeID, etc.) no cumple el patrón esperado.</summary>
public sealed class CodigoInvalidoException : PrestamosDomainException
{
    public CodigoInvalidoException(string tipoCodigo, string formatoEsperado)
        : base("CODIGO_INVALIDO", $"El código de {tipoCodigo} no es válido. Formato esperado: {formatoEsperado}.") { }
}

// ---------- Value Objects de contacto / datos personales ----------

public sealed class CorreoInvalidoException : PrestamosDomainException
{
    public CorreoInvalidoException(string correo)
        : base("CORREO_INVALIDO", $"El correo electrónico '{correo}' no tiene un formato válido.") { }
}

public sealed class TelefonoInvalidoException : PrestamosDomainException
{
    public TelefonoInvalidoException(string telefono)
        : base("TELEFONO_INVALIDO", $"El número de teléfono '{telefono}' no es válido. Debe tener 9 dígitos e iniciar con 9.") { }
}

public sealed class IngresosInvalidosException : PrestamosDomainException
{
    public IngresosInvalidosException(decimal ingresos)
        : base("INGRESOS_INVALIDOS", $"El monto de ingresos '{ingresos}' no es válido (debe ser mayor o igual a 0 y caber en DECIMAL(10,2)).") { }
}

// ---------- Reglas de negocio de Cliente (mapeadas a spClientesGuardar/Modificar) ----------

public sealed class ClienteMenorDeEdadException : PrestamosDomainException
{
    public ClienteMenorDeEdadException()
        : base("CLIENTE_MENOR_EDAD", "El cliente debe ser mayor de edad para solicitar un préstamo.") { }
}

public sealed class ClienteDocumentoDuplicadoException : PrestamosDomainException
{
    public ClienteDocumentoDuplicadoException(string numeroDocumento, bool esOtroCliente = false)
        : base("CLIENTE_DOCUMENTO_DUPLICADO",
            esOtroCliente
                ? $"El número de documento '{numeroDocumento}' ya existe en otro cliente."
                : $"El número de documento '{numeroDocumento}' ya existe en el sistema.") { }
}

public sealed class ClienteNoEncontradoException : PrestamosDomainException
{
    public ClienteNoEncontradoException(string clienteId)
        : base("CLIENTE_NO_ENCONTRADO", $"El cliente '{clienteId}' no existe en el sistema.") { }
}

public sealed class ClienteInactivoException : PrestamosDomainException
{
    public ClienteInactivoException(string clienteId)
        : base("CLIENTE_INACTIVO", $"El cliente '{clienteId}' no se encuentra activo.") { }
}

public sealed class ClienteConPrestamosActivosException : PrestamosDomainException
{
    public ClienteConPrestamosActivosException(string clienteId)
        : base("CLIENTE_CON_PRESTAMOS_ACTIVOS", $"El cliente '{clienteId}' no puede desactivarse porque tiene préstamos activos, morosos o en incumplimiento.") { }
}

public sealed class ClienteConSolicitudesEnEvaluacionException : PrestamosDomainException
{
    public ClienteConSolicitudesEnEvaluacionException(string clienteId)
        : base("CLIENTE_CON_SOLICITUDES_EN_EVALUACION", $"El cliente '{clienteId}' no puede desactivarse porque tiene solicitudes en evaluación.") { }
}

// ---------- Reglas de negocio de Cónyuge (mapeadas a spConyugues*) ----------

public sealed class ConyugeYaRegistradoException : PrestamosDomainException
{
    public ConyugeYaRegistradoException(string clienteId)
        : base("CONYUGE_YA_REGISTRADO", $"El cliente '{clienteId}' ya tiene un cónyuge registrado.") { }
}

public sealed class ConyugeDocumentoDuplicadoException : PrestamosDomainException
{
    public ConyugeDocumentoDuplicadoException(string numeroDocumento, bool esOtroRegistro = false)
        : base("CONYUGE_DOCUMENTO_DUPLICADO",
            esOtroRegistro
                ? $"El número de documento del cónyuge '{numeroDocumento}' ya existe en otro registro."
                : $"El número de documento del cónyuge '{numeroDocumento}' ya existe en el sistema.") { }
}

public sealed class ConyugeNoEncontradoException : PrestamosDomainException
{
    public ConyugeNoEncontradoException(string conyugeId)
        : base("CONYUGE_NO_ENCONTRADO", $"El cónyuge '{conyugeId}' no existe en el sistema.") { }
}

// ---------- Reglas de negocio de Referencia Personal / Observación ----------

public sealed class ReferenciaPersonalNoEncontradaException : PrestamosDomainException
{
    public ReferenciaPersonalNoEncontradaException(string referenciaId)
        : base("REFERENCIA_NO_ENCONTRADA", $"La referencia personal '{referenciaId}' no existe en el sistema.") { }
}

// ---------- Reglas de negocio de Préstamo y Cronograma ----------

public sealed class PrestamoNoEncontradoException : PrestamosDomainException
{
    public PrestamoNoEncontradoException(string prestamoId)
        : base("PRESTAMO_NO_ENCONTRADO", $"El préstamo '{prestamoId}' no existe en el sistema.") { }
}

public sealed class ClienteConMoraException : PrestamosDomainException
{
    public ClienteConMoraException(string clienteId)
        : base("CLIENTE_CON_MORA", $"El cliente '{clienteId}' tiene préstamos en morosidad o incumplimiento.") { }
}

public sealed class TipoPrestamoNoEncontradoException : PrestamosDomainException
{
    public TipoPrestamoNoEncontradoException(string tipoPrestamoId)
        : base("TIPO_PRESTAMO_NO_ENCONTRADO", $"El tipo de préstamo '{tipoPrestamoId}' no existe.") { }
}

public sealed class CatalogoPrestamoInactivoException : PrestamosDomainException
{
    public CatalogoPrestamoInactivoException(string catalogo, string id)
        : base("CATALOGO_PRESTAMO_INACTIVO", $"El registro '{id}' del catálogo {catalogo} no existe o está inactivo.") { }
}

public sealed class PrestamoNoVigenteException : PrestamosDomainException
{
    public PrestamoNoVigenteException(string prestamoId)
        : base("PRESTAMO_NO_VIGENTE", $"El préstamo '{prestamoId}' no se encuentra vigente.") { }
}

public sealed class CronogramaNoEncontradoException : PrestamosDomainException
{
    public CronogramaNoEncontradoException(string referencia)
        : base("CRONOGRAMA_NO_ENCONTRADO", $"No se encontró el cronograma '{referencia}'.") { }
}
