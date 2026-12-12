using System;
using System.Threading.Tasks;
using Soenneker.Fixtures.Integration.Abstract;

namespace Soenneker.Fixtures.Integration.Tests;

internal sealed class TestFactoryHolder(Exception? failure = null) : IFactoryHolder
{
    internal bool Disposed { get; private set; }

    public ValueTask DisposeIfCreated()
    {
        Disposed = true;
        return failure is null ? ValueTask.CompletedTask : ValueTask.FromException(failure);
    }
}
