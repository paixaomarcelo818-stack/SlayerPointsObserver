using IdleSlayerModMenuCore;

var tests = new (string Name, Action Run)[]
{
    ("minimum boundary", () => Equal(2f, MultiplierRange.Normalize(2f))),
    ("maximum boundary", () => Equal(200f, MultiplierRange.Normalize(200f))),
    ("clamps values below minimum", () => Equal(2f, MultiplierRange.Normalize(-10f))),
    ("clamps values above maximum", () => Equal(200f, MultiplierRange.Normalize(999f))),
    ("NaN normalizes to minimum", () => Equal(2f, MultiplierRange.Normalize(float.NaN))),
    ("positive infinity normalizes to maximum", () => Equal(200f, MultiplierRange.Normalize(float.PositiveInfinity))),
    ("negative infinity normalizes to minimum", () => Equal(2f, MultiplierRange.Normalize(float.NegativeInfinity))),
    ("valid values are accepted", () => True(MultiplierRange.IsValid(25f))),
    ("invalid values are rejected", () => False(MultiplierRange.IsValid(201f))),
    ("NaN is invalid", () => False(MultiplierRange.IsValid(float.NaN))),
    ("positive infinity is invalid", () => False(MultiplierRange.IsValid(float.PositiveInfinity))),
    ("negative infinity is invalid", () => False(MultiplierRange.IsValid(float.NegativeInfinity))),
    ("apply multiplies ordinary values", () => Equal(150f, MultiplierRange.Apply(10f, 15f))),
    ("apply clamps low multiplier", () => Equal(20f, MultiplierRange.Apply(10f, 1f))),
    ("apply clamps high multiplier", () => Equal(2000f, MultiplierRange.Apply(10f, 500f))),
    ("apply uses minimum for NaN multiplier", () => Equal(20f, MultiplierRange.Apply(10f, float.NaN))),
    ("apply rejects NaN base", () => Equal(0f, MultiplierRange.Apply(float.NaN, 15f))),
    ("apply rejects infinite base", () => Equal(0f, MultiplierRange.Apply(float.PositiveInfinity, 15f))),
    ("apply rejects negative base", () => Equal(0f, MultiplierRange.Apply(-10f, 15f))),
    ("apply saturates overflow", () => Equal(float.MaxValue, MultiplierRange.Apply(float.MaxValue, 200f))),
    ("declared game target is 7.4.5", () => StringEqual("7.4.5", GameVersionCompatibilityService.DeclaredTargetVersion)),
    ("declared Android version code is 896", () => True(GameVersionCompatibilityService.DeclaredTargetVersionCode == 896)),
    ("7.4.5 target remains unverified", () =>
    {
        var result = new GameVersionCompatibilityService().Evaluate("7.4.5");
        True(result.Status == GameVersionCompatibilityStatus.KnownTargetUnverified);
        False(result.CanModifyGame);
    }),
    ("previous 7.4.4 is no longer the declared target", () =>
    {
        var result = new GameVersionCompatibilityService().Evaluate("7.4.4");
        True(result.Status == GameVersionCompatibilityStatus.UnrecognizedVersion);
        False(result.CanModifyGame);
    }),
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
    if (expected == actual)
        return;

    if (float.IsNaN(expected) || float.IsNaN(actual) ||
        Math.Abs((double)expected - actual) > 0.0001d)
        throw new InvalidOperationException($"Expected {expected}, got {actual}.");
}

static void StringEqual(string expected, string actual)
{
    if (!string.Equals(expected, actual, StringComparison.Ordinal))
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
