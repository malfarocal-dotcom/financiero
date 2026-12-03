namespace PrestamosFinancieros.Persistencia.Constantes;

/// <summary>Nombres exactos de los SP usados por el módulo de clientes.</summary>
public static class ProcedimientosCliente
{
    public static class Personas
    {
        public const string Guardar = "spPersonasGuardar";
        public const string Modificar = "spPersonasModificar";
    }

    public const string Guardar = "spClientesGuardar";
    public const string Modificar = "spClientesModificar";
    public const string Eliminar = "spClientesEliminar";
    public const string ListarCompleto = "spClientesListarCompleto";
    public const string ListarPorIdCompleto = "spClientesListarPorIDCompleto";
    public const string ListarPorDocumentoCompleto = "spClientesListarPorDocumentoCompleto";
    public const string ExisteNumeroDocumento = "spClientesExisteNumeroDocumento";
    public const string TienePrestamosNoCancelados = "spClientesTienePrestamosNoCancelados";
    public const string TieneSolicitudesEnEvaluacion = "spClientesTieneSolicitudesEnEvaluacion";

    public static class Conyuges
    {
        public const string Guardar = "spConyuguesGuardar";
        public const string Modificar = "spConyuguesModificar";
        public const string Eliminar = "spConyuguesEliminar";
        public const string ListarPorIdCompleto = "spConyuguesListarPorIDCompleto";
        public const string ListarPorClienteCompleto = "spConyuguesListarPorClienteCompleto";
        public const string ExisteParaCliente = "spConyuguesExisteParaCliente";
        public const string ExisteNumeroDocumento = "spConyuguesExisteNumeroDocumento";
    }

    public static class ReferenciasPersonales
    {
        public const string Guardar = "spReferenciasPersonalesGuardar";
        public const string Modificar = "spReferenciasPersonalesModificar";
        public const string Eliminar = "spReferenciasPersonalesEliminar";
        public const string ListarPorIdCompleto = "spReferenciasPersonalesListarPorIDCompleto";
        public const string ListarPorClienteCompleto = "spReferenciasPersonalesListarPorClienteCompleto";
        public const string ExisteNumeroDocumento = "spReferenciasPersonalesExisteNumeroDocumento";
    }
}
