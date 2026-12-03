namespace PrestamosFinancieros.Persistencia.Constantes;

/// <summary>
/// Contiene los nombres exactos de los procedimientos almacenados para préstamos en la base de datos BDFinanciera.
/// </summary>
public static class ProcedimientosPrestamo
{
    // Procedimientos principales para la tabla dbo.Prestamos
    public const string Guardar = "spPrestamosGuardar";
    public const string ClienteTieneMoraOIncumplimiento = "spPrestamosClienteTieneMoraOIncumplimiento";

    public static class TiposPrestamos
    {
        public const string ListarPorId = "spTiposPrestamosListarPorID";
    }

    public static class Catalogos
    {
        public const string EmpleadoListarPorId = "spEmpleadosListarPorID";
        public const string ModalidadPagoListarPorId = "spModalidadesPagoListarPorID";
        public const string MonedaListarPorId = "spMonedasListarPorID";
    }
}
