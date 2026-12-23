using Soenneker.NewYorkFed.HttpClients.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.NewYorkFed.HttpClients.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class NewYorkFedOpenApiHttpClientTests : HostedUnitTest
{
    private readonly INewYorkFedOpenApiHttpClient _httpclient;

    public NewYorkFedOpenApiHttpClientTests(Host host) : base(host)
    {
        _httpclient = Resolve<INewYorkFedOpenApiHttpClient>(true);
    }

    [Test]
    public async System.Threading.Tasks.Task UsesProviderOrigin()
    {
        var client = await _httpclient.Get();
        await Assert.That(client.BaseAddress!.AbsoluteUri.TrimEnd('/')).IsEqualTo("https://markets.newyorkfed.org");
    }
}


