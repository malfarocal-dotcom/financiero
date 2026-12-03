using PrestamosFinancieros.Dominio.Excepciones;

namespace PrestamosFinancieros.Dominio.ObjetosValor;

/// <summary>
/// Ingresos mensuales del cliente (Clientes.ClienteIngresos, DECIMAL(10,2)).
/// Debe ser un monto no negativo y caber en los ocho dígitos enteros de la columna.
/// </summary>
public sealed record Ingresos
{
    private const decimal Minimo = 0m;
    private const decimal Maximo = 99_999_999.99m;

    public decimal Valor { get; }

    private Ingresos(decimal valor) => Valor = valor;

    /// <exception cref="IngresosInvalidosException">Si el monto es negativo o excede DECIMAL(10,2).</exception>
    public static Ingresos Crear(decimal ingresos)
    {
        if (ingresos < Minimo || ingresos > Maximo)
            throw new IngresosInvalidosException(ingresos);

        return new Ingresos(Math.Round(ingresos, 2));
    }

    public override string ToString() => Valor.ToString("N2");
}
