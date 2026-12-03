using System.Data;
using Microsoft.Data.SqlClient;
using PrestamosFinancieros.Dominio.Entidades;

namespace PrestamosFinancieros.Persistencia.AccesoDatos;

/// <summary>Centraliza los diez parámetros exactos de spPersonasGuardar/Modificar.</summary>
internal static class ParametrosPersonaSql
{
    public static void Agregar(SqlCommand comando, Persona persona)
    {
        comando.Parameters.Add("@PersonaID", SqlDbType.NChar, 8).Value = persona.Id.Valor;
        comando.Parameters.Add("@PersonaTipoDocumentoID", SqlDbType.NChar, 8).Value = persona.TipoDocumentoId.Valor;
        comando.Parameters.Add("@PersonaApellidoPaterno", SqlDbType.NVarChar, 50).Value = persona.ApellidoPaterno;
        comando.Parameters.Add("@PersonaApellidoMaterno", SqlDbType.NVarChar, 50).Value = persona.ApellidoMaterno;
        comando.Parameters.Add("@PersonaNombres", SqlDbType.NVarChar, 50).Value = persona.Nombres;
        comando.Parameters.Add("@PersonaTelefono", SqlDbType.NVarChar, 20).Value = persona.Telefono.Numero;
        comando.Parameters.Add("@PersonaCorreo", SqlDbType.NVarChar, 50).Value = persona.Correo.Valor;
        comando.Parameters.Add("@PersonaDireccion", SqlDbType.NVarChar, 50).Value = persona.Direccion;
        comando.Parameters.Add("@PersonaNumeroDocumento", SqlDbType.NVarChar, 20).Value = persona.NumeroDocumento.Valor;
        comando.Parameters.Add("@PersonaFechaNacimiento", SqlDbType.Date).Value = persona.FechaNacimiento.ToDateTime(TimeOnly.MinValue);
    }
}
