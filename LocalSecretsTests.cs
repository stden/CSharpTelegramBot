using Xunit;

public class LocalSecretsTests
{
    [Fact]
    public void PreservesJsonEscapesAndEquals()
    {
        const string json = """{"fake":"line1\nline2=="}""";
        using var reader = new StringReader("# example\nGOOGLE_CREDENTIALS='" + json + "'\n");
        var local = LocalSecrets.Read(reader);
        Assert.Equal(json, LocalSecrets.Require("GOOGLE_CREDENTIALS", local, _ => null));
    }

    [Fact]
    public void ProcessEnvironmentWins()
    {
        using var reader = new StringReader("TELEGRAM_BOT_TOKEN=local-value");
        var local = LocalSecrets.Read(reader);
        Assert.Equal("process-value", LocalSecrets.Require("TELEGRAM_BOT_TOKEN", local, _ => "process-value"));
    }

    [Fact]
    public void BlankSecretsFailWithoutLeakingValues()
    {
        using var reader = new StringReader("GOOGLE_CREDENTIALS=\n");
        var local = LocalSecrets.Read(reader);
        var exception = Assert.Throws<InvalidOperationException>(
            () => LocalSecrets.Require("GOOGLE_CREDENTIALS", local, _ => " "));
        Assert.Contains("GOOGLE_CREDENTIALS", exception.Message);
    }
}
