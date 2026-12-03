using System.Data;
using Microsoft.Data.SqlClient;
using PrestamosFinancieros.Dominio.Entidades;
using PrestamosFinancieros.Dominio.Enums;
using PrestamosFinancieros.Dominio.ObjetosValor;
using PrestamosFinancieros.Dominio.Repositorios;
using PrestamosFinancieros.Persistencia.Conexion;

namespace PrestamosFinancieros.Persistencia.AccesoDatos;

/// <summary>Lee y guarda importes calculados en C#. La cabecera y sus cuotas se guardan atómicamente.</summary>
public sealed class CronogramaDAO(IConexionSqlServer conexion) : ICronogramaRepository
{
    public async Task<Cronograma?> ObtenerActivoAsync(PrestamoId prestamoId, CancellationToken ct = default)
    {
        using var db = await conexion.AbrirConexionAsync(ct);
        using var comando = new SqlCommand("spCronogramasObtenerActivo", db) { CommandType = CommandType.StoredProcedure };
        comando.Parameters.Add("@PrestamoID", SqlDbType.NChar, 8).Value = prestamoId.Valor;
        using var r = await comando.ExecuteReaderAsync(ct);
        if (!await r.ReadAsync(ct)) return null;
        var id = CronogramaId.Crear(r.GetString(r.GetOrdinal("CronogramaID")).Trim());
        var tem = (decimal)r["CronogramaTEM"];
        var cuota = (decimal)r["CronogramaCuotaFija"];
        var numero = (int)r["CronogramaNumeroCuotas"];
        var fecha = (DateTime)r["CronogramaFechaGeneracion"];
        CondicionesCronograma? condiciones = r["CronogramaMontoBase"] is DBNull || r["CronogramaTEABase"] is DBNull || r["CronogramaDesembolsoBase"] is DBNull
            ? null : new((decimal)r["CronogramaMontoBase"], numero, (decimal)r["CronogramaTEABase"], DateOnly.FromDateTime((DateTime)r["CronogramaDesembolsoBase"]));
        await r.NextResultAsync(ct);
        var detalles = new List<DetalleCronograma>();
        while (await r.ReadAsync(ct))
            detalles.Add(new(r.GetString(r.GetOrdinal("DetalleCronogramaID")).Trim(), (int)r["DetalleCronogramaNumeroCuota"],
                DateOnly.FromDateTime((DateTime)r["DetalleCronogramaFechaVencimiento"]), (decimal)r["DetalleCronogramaSaldoAnterior"],
                (decimal)r["DetalleCronogramaInteres"], (decimal)r["DetalleCronogramaAmortizacion"], (decimal)r["DetalleCronogramaCuota"],
                (decimal)r["DetalleCronogramaSaldoPendiente"], EstadoDetalleCronogramaExtensions.DesdeCodigo(r["DetalleCronogramaEstado"].ToString()!.Trim()[0])));
        return Cronograma.Reconstruir(id, prestamoId, tem, cuota, numero, fecha, EstadoCronograma.Activo, detalles, condiciones);
    }

    public async Task GuardarAsync(Cronograma c, CancellationToken ct = default)
    {
        using var db = await conexion.AbrirConexionAsync(ct);
        using var tx = System.Transactions.Transaction.Current is null ? (SqlTransaction)await db.BeginTransactionAsync(ct) : null;
        using (var desactivar = new SqlCommand("spCronogramasDesactivarPorPrestamo", db, tx) { CommandType = CommandType.StoredProcedure })
        {
            desactivar.Parameters.Add("@PrestamoID", SqlDbType.NChar, 8).Value = c.PrestamoId.Valor;
            await desactivar.ExecuteNonQueryAsync(ct);
        }
        using (var cabecera = new SqlCommand("spCronogramasGuardar", db, tx) { CommandType = CommandType.StoredProcedure })
        {
            cabecera.Parameters.Add("@CronogramaID", SqlDbType.NChar, 8).Value = c.Id.Valor;
            cabecera.Parameters.Add("@PrestamoID", SqlDbType.NChar, 8).Value = c.PrestamoId.Valor;
            Importe(cabecera, "@TEM", c.Tem, 10, 8);
            Importe(cabecera, "@CuotaFija", c.CuotaFija);
            cabecera.Parameters.Add("@NumeroCuotas", SqlDbType.Int).Value = c.NumeroCuotas;
            cabecera.Parameters.Add("@FechaGeneracion", SqlDbType.DateTime).Value = c.FechaGeneracion;
            Importe(cabecera, "@MontoBase", c.Condiciones!.Monto);
            Importe(cabecera, "@TEABase", c.Condiciones.Tea, 10, 8);
            cabecera.Parameters.Add("@DesembolsoBase", SqlDbType.Date).Value = c.Condiciones.Desembolso.ToDateTime(TimeOnly.MinValue);
            await cabecera.ExecuteNonQueryAsync(ct);
        }
        foreach (var d in c.Detalles)
        {
            using var comando = new SqlCommand("spDetalleCronogramasGuardar", db, tx) { CommandType = CommandType.StoredProcedure };
            comando.Parameters.Add("@DetalleID", SqlDbType.NChar, 8).Value = d.Id;
            comando.Parameters.Add("@CronogramaID", SqlDbType.NChar, 8).Value = c.Id.Valor;
            comando.Parameters.Add("@Numero", SqlDbType.Int).Value = d.NumeroCuota;
            comando.Parameters.Add("@Vencimiento", SqlDbType.Date).Value = d.FechaVencimiento.ToDateTime(TimeOnly.MinValue);
            Importe(comando, "@SaldoAnterior", d.SaldoAnterior);
            Importe(comando, "@Interes", d.Interes);
            Importe(comando, "@Amortizacion", d.Amortizacion);
            Importe(comando, "@Cuota", d.Cuota);
            Importe(comando, "@SaldoPendiente", d.SaldoPendiente);
            await comando.ExecuteNonQueryAsync(ct);
        }
        if (tx is not null) await tx.CommitAsync(ct);
    }

    private static void Importe(SqlCommand comando, string nombre, decimal valor, byte precision = 12, byte escala = 2)
    {
        var p = comando.Parameters.Add(nombre, SqlDbType.Decimal);
        p.Precision = precision; p.Scale = escala; p.Value = valor;
    }
}
