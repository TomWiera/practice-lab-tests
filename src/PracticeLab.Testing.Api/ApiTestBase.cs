using PracticeLab.Testing.Api.Auth;
using PracticeLab.Testing.Api.Clients;
using PracticeLab.Testing.Core.Running;

namespace PracticeLab.Testing.Api;

public abstract class ApiTestBase : TestBase
{
    protected HttpBinClient Api => Resolve<HttpBinClient>();

    protected RawApiClient RawApi => Resolve<RawApiClient>();

    protected ITokenProvider Tokens => Resolve<ITokenProvider>();
}
