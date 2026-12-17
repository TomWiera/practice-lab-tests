using System.Net;
using System.Net.Http.Headers;
using System.Net.Mime;
using Allure.NUnit.Attributes;
using PracticeLab.Testing.Api;
using PracticeLab.Testing.Api.Auth;
using PracticeLab.Testing.Api.Models;

namespace PracticeLab.Api.Tests;

[AllureFeature("Integrations API")]
public sealed class HttpEchoTests : ApiTestBase
{
    [Test]
    [Category(TestCategories.Api)]
    [Scenario(ScenarioIds.ApiEcho)]
    public async Task Echo_returns_query_and_json_payload_unchanged()
    {
        var query = new Dictionary<string, string> { ["run"] = TestData.UniqueSuffix, ["scope"] = "practice lab" };
        var payload = new TicketPayload($"Flaky checkout {TestData.UniqueSuffix}", "high", ["ui", "regression"]);

        var echoedQuery = await Api.GetEchoAsync(query);
        var echoedPayload = await Api.PostJsonAsync(payload);

        Assert.Multiple(() =>
        {
            Assert.That(echoedQuery.Args, Is.EquivalentTo(query), "query arguments");
            Assert.That(echoedPayload.Json, Is.Not.Null, "JSON body");
            Assert.That(echoedPayload.Json!.Title, Is.EqualTo(payload.Title), "title");
            Assert.That(echoedPayload.Json.Labels, Is.EqualTo(payload.Labels), "labels");
            Assert.That(echoedPayload.Headers["Content-Type"], Does.StartWith(MediaTypeNames.Application.Json), "content type");
        });
    }

    [Test]
    [Category(TestCategories.Api)]
    [Scenario(ScenarioIds.ApiBearerAuth)]
    public async Task Bearer_endpoint_accepts_the_configured_token()
    {
        if (!Tokens.HasToken)
        {
            Assert.Inconclusive($"Set {ConfiguredTokenProvider.EnvironmentVariable} to run this test.");
        }

        var response = await Api.GetBearerAsync();

        Assert.Multiple(() =>
        {
            Assert.That(response.Authenticated, Is.True, "authenticated flag");
            Assert.That(response.Token, Is.Not.Empty, "echoed token");
        });
    }

    [Test]
    [Category(TestCategories.Api)]
    [Scenario(ScenarioIds.ApiBearerAuth)]
    public async Task Bearer_endpoint_rejects_requests_without_a_token()
    {
        using var response = await RawApi.GetAsync("bearer");

        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized), "status");
            Assert.That(response.Headers.WwwAuthenticate.Select(header => header.Scheme), Has.Member("Bearer"), "challenge scheme");
        });
    }

    [TestCase(HttpStatusCode.BadRequest)]
    [TestCase(HttpStatusCode.NotFound)]
    [TestCase(HttpStatusCode.InternalServerError)]
    [Category(TestCategories.Api)]
    [Scenario(ScenarioIds.ApiErrorStatuses)]
    public async Task Error_statuses_reach_the_caller_unchanged(HttpStatusCode status)
    {
        using var response = await RawApi.GetAsync($"status/{(int)status}");

        Assert.That(response.StatusCode, Is.EqualTo(status));
    }

    [Test]
    [Category(TestCategories.Api)]
    [Scenario(ScenarioIds.ApiErrorStatuses)]
    public async Task Wrong_method_and_wrong_auth_scheme_are_refused()
    {
        using var wrongMethod = await RawApi.SendAsync(HttpMethod.Get, "post");
        using var wrongScheme = await RawApi.GetAsync("bearer", new AuthenticationHeaderValue("Basic", TestData.UniqueSuffix));

        Assert.Multiple(() =>
        {
            Assert.That(wrongMethod.StatusCode, Is.EqualTo(HttpStatusCode.MethodNotAllowed), "GET on a POST endpoint");
            Assert.That(wrongScheme.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized), "basic credentials on a bearer endpoint");
        });
    }
}
