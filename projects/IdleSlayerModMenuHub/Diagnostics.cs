using MelonLoader;

namespace IdleSlayerModMenuHub;

public sealed class Diagnostics
{
    private readonly MelonLogger.Instance _logger;
    private readonly List<string> _messages = new();

    public Diagnostics(MelonLogger.Instance logger) => _logger = logger;

    public bool Enabled { get; set; } = true;

    public IReadOnlyList<string> Messages => _messages.AsReadOnly();

    public void Info(string message)
    {
        if (!Enabled)
            return;

        _messages.Add("[INFO] " + message);
        _logger.Msg(message);
    }

    public void Warn(string message)
    {
        if (!Enabled)
            return;

        _messages.Add("[WARN] " + message);
        _logger.Warning(message);
    }
}
