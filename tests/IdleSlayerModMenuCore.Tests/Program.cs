using IdleSlayerModMenuCore;

var tests = new (string Name, Action Run)[]
{
    ("minimum boundary", () => Equal(2f, MultiplierRange.Normalize(2f))),
    ("maximum boundary", () => Equal(200f, MultiplierRange.Normalize(200f))),
    ("clamps values below minimum", () => Equal(2f, MultiplierRange.Normalize(-10f))),
    ("clamps values above maximum", () => Equal(200f, MultiplierRange.Normalize(999f))),
    ("NaN falls back to minimum", () => Equal(2f, MultiplierRange.Normalize(float.NaN))),
    ("positive infinity clamps to maximum", () => Equal(200f, MultiplierRange.Normalize(float.PositiveInfinity))),
    ("negative infinity clamps to minimum", () => Equal(2f, MultiplierRange.Normalize(float.NegativeInfinity))),
    ("valid values are accepted", () => True(MultiplierRange.IsValid(25f))),
    ("invalid values are rejected", () => False(MultiplierRange.IsValid(201f))),
    ("NaN is invalid", () => False(MultiplierRange.IsValid(float.NaN))),
};

var failed = 0;
foreach (var test in tests)
{
    try
    {
        test.Run();
        Console.WriteLine($"PASS {test.Name}");
    }
    catch (Exception ex)
    {
        failed++;
        Console.WriteLine($"FAIL {test.Name}: {ex.Message}");
    }
}

Console.WriteLine($"Result: {tests.Length - failed}/{tests.Length} passed.");
return failed == 0 ? 0 : 1;

static void Equal(float expected, float actual)
{
    if (Math.Abs(expected - actual) > 0.0001f)
        throw new InvalidOperationException($"Expected {expected}, got {actual}.");
}

static void True(bool value)
{
    if (!value) throw new InvalidOperationException("Expected true.");
}

static void False(bool value)
{
    if (value) throw new InvalidOperationException("Expected false.");
}
