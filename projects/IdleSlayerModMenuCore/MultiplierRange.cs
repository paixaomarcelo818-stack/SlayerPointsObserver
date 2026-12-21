namespace IdleSlayerModMenuCore;

/// <summary>
/// Regras numéricas puras para os multiplicadores experimentais.
/// Valores configuráveis são normalizados para o intervalo inclusivo de 2x a 200x.
/// </summary>
public static class MultiplierRange
{
    public const float Minimum = 2f;
    public const float Maximum = 200f;

    /// <summary>
    /// Normaliza valores inválidos ou fora da faixa. NaN usa o mínimo;
    /// infinitos positivos/negativos usam o limite correspondente.
    /// </summary>
    public static float Normalize(float value)
    {
        if (float.IsNaN(value) || float.IsNegativeInfinity(value))
            return Minimum;

        if (float.IsPositiveInfinity(value))
            return Maximum;

        return Math.Max(Minimum, Math.Min(Maximum, value));
    }

    /// <summary>
    /// Aplica o multiplicador normalizado a uma base finita e não negativa.
    /// Bases inválidas/negativas retornam zero e overflow é saturado em float.MaxValue.
    /// </summary>
    public static float Apply(float baseValue, float multiplier)
    {
        if (float.IsNaN(baseValue) ||
            float.IsInfinity(baseValue) ||
            baseValue <= 0f)
            return 0f;

        var result = (double)baseValue * Normalize(multiplier);
        return result >= float.MaxValue ? float.MaxValue : (float)result;
    }

    public static bool IsValid(float value) =>
        !float.IsNaN(value) &&
        !float.IsInfinity(value) &&
        value >= Minimum &&
        value <= Maximum;
}
