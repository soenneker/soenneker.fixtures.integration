using System;
using System.Threading.Tasks;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.Fixtures.Integration.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public class IntegrationFixtureTests : HostedUnitTest
{

    public IntegrationFixtureTests(Host host) : base(host)
    {
    }

    [Test]
    public async Task Cleanup_attempts_every_factory_and_reports_all_failures()
    {
        var first = new TestFactoryHolder(new InvalidOperationException());
        var second = new TestFactoryHolder(new ArgumentException());
        var last = new TestFactoryHolder();

        try
        {
            await IntegrationFixture.DisposeFactories([first, second, last]);
            throw new InvalidOperationException("Expected disposal failures.");
        }
        catch (AggregateException errors)
        {
            await Assert.That(errors.InnerExceptions.Count).IsEqualTo(2);
            await Assert.That(last.Disposed).IsTrue();
        }
    }
}
