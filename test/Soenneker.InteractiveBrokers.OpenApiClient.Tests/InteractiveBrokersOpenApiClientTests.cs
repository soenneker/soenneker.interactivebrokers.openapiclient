using System.Threading.Tasks;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.InteractiveBrokers.OpenApiClient.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class InteractiveBrokersOpenApiClientTests : HostedUnitTest
{
    public InteractiveBrokersOpenApiClientTests(Host host) : base(host)
    {
    }

    [Test]
    public async Task BuildsProviderRequest()
    {
        using var adapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider());
        var client = new InteractiveBrokersOpenApiClient(adapter);
        var request = client.V1.Api.Iserver.Marketdata.Snapshot.ToGetRequestInformation(q => { q.QueryParameters.Conids = "265598"; q.QueryParameters.Fields = "7636"; });
        await Assert.That(request.URI.AbsoluteUri).IsEqualTo("https://api.ibkr.com/v1/api/iserver/marketdata/snapshot?conids=265598&fields=7636");
    }

    [Test]
    public async Task FormatsAccountAndModelOrdersWithoutSendingThem()
    {
        using var adapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider());
        var account = new InteractiveBrokersOpenApiClient(adapter).V1.Api.Iserver.Account;
        var standard = account.ByAccountId["ExampleAccount"].Orders.ToPostRequestInformation(new Models.OrdersSubmissionRequest());
        var portfolio = account.ByModelCode["ExampleModel"].Orders.ToPostRequestInformation(new Models.TradingFaModelPortfoliosSubmitModelPortfolioOrderRequest());
        await Assert.That(standard.URI.AbsolutePath).IsEqualTo("/v1/api/iserver/account/ExampleAccount/orders");
        await Assert.That(portfolio.URI.AbsolutePath).IsEqualTo("/v1/api/iserver/account/ExampleModel/orders");
    }
}
