using Browserstack.Core.Authentication;
using Browserstack.Core.Authentication.Basic;

namespace Browserstack;

internal sealed class AuthSchemes
{
    public IAuthScheme BasicAuth { get; }

    public AuthSchemes(BrowserstackClientOptions options)
    {
        BasicAuth =
            BasicAuthScheme.Create(
                "BasicAuth",
                options.BasicAuthProvider,
                options.BasicAuth.WithEnvironmentDefaults(
                    "BROWSERSTACK_BASIC_AUTH_USERNAME",
                    "BROWSERSTACK_BASIC_AUTH_PASSWORD"));
    }
}
