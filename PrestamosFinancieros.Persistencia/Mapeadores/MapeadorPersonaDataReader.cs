using System.Data;
using PrestamosFinancieros.Dominio.Entidades;
using PrestamosFinancieros.Dominio.ObjetosValor;

namespace PrestamosFinancieros.Persistencia.Mapeadores;

/// <summary>Mapeo reutilizable de las columnas Persona* presentes en los JOIN.</summary>
internal static class MapeadorPersonaDataReader
{
    public static Persona Mapear(IDataRecord record) => Persona.Reconstruir(
        PersonaId.Crear(Texto(record, "PersonaID")),
        TipoDocumentoId.Crear(Texto(record, "PersonaTipoDocumentoID")),
        Texto(record, "PersonaApellidoPaterno"),
        Texto(record, "PersonaApellidoMaterno"),
        Texto(record, "PersonaNombres"),
        Telefono.Crear(Texto(record, "PersonaTelefono")),
        CorreoElectronico.Crear(Texto(record, "PersonaCorreo")),
        Texto(record, "PersonaDireccion"),
        NumeroDocumento.Crear(Texto(record, "PersonaNumeroDocumento")),
        DateOnly.FromDateTime(Convert.ToDateTime(record.GetValue(record.GetOrdinal("PersonaFechaNacimiento")))));

    private static string Texto(IDataRecord record, string columna) =>
        Convert.ToString(record.GetValue(record.GetOrdinal(columna)))!.Trim();
}
