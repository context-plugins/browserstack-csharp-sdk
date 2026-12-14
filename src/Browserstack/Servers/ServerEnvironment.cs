namespace Browserstack.Servers;

public enum ServerEnvironment
{
    /// <summary>
    /// BrowserStack Automate API base URL
    /// </summary>
    Production,
}

public static class ServerEnvironmentExtensions
{
    extension(ServerEnvironment)
    {
        public static ServerEnvironment Default() => ServerEnvironment.Production;
    }
}
