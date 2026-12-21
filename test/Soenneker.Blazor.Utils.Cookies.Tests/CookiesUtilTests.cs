using Soenneker.Blazor.Utils.Cookies.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.Blazor.Utils.Cookies.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class CookiesUtilTests : HostedUnitTest
{
    private readonly ICookiesUtil _blazorlibrary;

    public CookiesUtilTests(Host host) : base(host)
    {
        _blazorlibrary = Resolve<ICookiesUtil>(true);
    }

    [Test]
    public void Default()
    {

    }

    [Test]
    public void Custom_options_keep_validation_and_default_path()
    {
        var options = new Dtos.CookieOptions { Domain = "invalid;domain" };
        try
        {
            _ = _blazorlibrary.Set("name", "value", options);
        }
        catch (System.ArgumentException) when (options.Path == "/")
        {
            return;
        }

        throw new System.InvalidOperationException();
    }
}
