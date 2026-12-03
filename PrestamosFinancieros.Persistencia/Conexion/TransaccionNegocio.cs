using System.Transactions;
using PrestamosFinancieros.Dominio.Repositorios;

namespace PrestamosFinancieros.Persistencia.Conexion;

public sealed class TransaccionNegocio : ITransaccionNegocio
{
    public async Task<T> EjecutarAsync<T>(Func<Task<T>> accion, CancellationToken cancellationToken = default)
    {
        using var alcance = new TransactionScope(TransactionScopeOption.Required,
            new TransactionOptions { IsolationLevel = IsolationLevel.Serializable,
                Timeout = TransactionManager.DefaultTimeout }, TransactionScopeAsyncFlowOption.Enabled);
        var resultado = await accion();
        cancellationToken.ThrowIfCancellationRequested();
        alcance.Complete();
        return resultado;
    }
}
