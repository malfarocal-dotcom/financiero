namespace PrestamosFinancieros.Dominio.ObjetosValor;

/// <summary>Condiciones utilizadas en el cálculo; permiten detectar cambios para RN-09.</summary>
public sealed record CondicionesCronograma(decimal Monto, int Cuotas, decimal Tea, DateOnly Desembolso);
