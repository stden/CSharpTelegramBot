internal static class LocalSecrets
{
    internal static IReadOnlyDictionary<string, string> ReadFile(string path)
    {
        if (!File.Exists(path))
            return new Dictionary<string, string>(StringComparer.Ordinal);

        using var reader = File.OpenText(path);
        return Read(reader);
    }

    internal static IReadOnlyDictionary<string, string> Read(TextReader reader)
    {
        var entries = new Dictionary<string, string>(StringComparer.Ordinal);
        while (reader.ReadLine() is { } raw)
        {
            var line = raw.Trim();
            if (line.Length == 0 || line.StartsWith('#'))
                continue;
            var separator = line.IndexOf('=');
            if (separator <= 0)
                continue;
            var key = line[..separator].Trim();
            if (key is not ("GOOGLE_CREDENTIALS" or "TELEGRAM_BOT_TOKEN"))
                continue;
            var value = line[(separator + 1)..].Trim();
            if (value.Length >= 2 && ((value[0] == '"' && value[^1] == '"') ||
                                      (value[0] == '\'' && value[^1] == '\'')))
                value = value[1..^1];
            entries[key] = value;
        }

        return entries;
    }

    internal static string Require(string key, IReadOnlyDictionary<string, string> local,
        Func<string, string?> getEnvironment)
    {
        var environment = getEnvironment(key);
        if (!string.IsNullOrWhiteSpace(environment))
            return environment;
        if (local.TryGetValue(key, out var fromFile) && !string.IsNullOrWhiteSpace(fromFile))
            return fromFile;
        throw new InvalidOperationException($"Set {key} in the environment or local .env.");
    }
}
