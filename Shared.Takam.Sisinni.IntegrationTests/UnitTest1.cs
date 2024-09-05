using Microsoft.AspNetCore.Mvc.Testing;
using Shard.Shared.Web.IntegrationTests;
using Shard.Takam.Sisinni.Api;
using Xunit.Abstractions;

namespace Shared.Takam.Sisinni.IntegrationTests;
public class IntegrationTests : BaseIntegrationTests<Program>
{
    public IntegrationTests(WebApplicationFactory<Program> factory, ITestOutputHelper testOutputHelper) : base(factory, testOutputHelper)
    {
    }
}
