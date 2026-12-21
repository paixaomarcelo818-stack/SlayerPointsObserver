namespace IdleSlayerModMenuCore;

/// <summary>
/// Regras puras e independentes do jogo para os valores configuráveis do protótipo.
/// </summary>
public static class MultiplierRange
{
    public const float Minimum = 2f;
    public const float Maximum = 200f;

    public static float Normalize(float value)
    {
        if (float.IsNaN(value))
            return Minimum;

        if (float.IsPositiveInfinity(value))
            return Maximum;

        if (float.IsNegativeInfinity(value))
            return Minimum;

        return Math.Max(Minimum, Math.Min(Maximum, value));
    }

    public static bool IsValid(float value) =>
        !float.IsNaN(value) &&
        !float.IsInfinity(value) &&
        value >= Minimum &&
        value <= Maximum;
}
