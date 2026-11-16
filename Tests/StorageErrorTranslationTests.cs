using System.Data.Common;
using DataAccessLayer;
using Xunit;

namespace Tests;

public class StorageErrorTranslationTests
{
    [Fact]
    public void ProviderFailureWrappedByEf_IsStillTranslated()
    {
        var failure = new InvalidOperationException("EF transient failure", new ProviderException());
        var error = Assert.Throws<DataAccessException>(() => StorageErrors.Run<int>(() => throw failure));
        Assert.Same(failure, error.InnerException);
    }

    [Fact]
    public void PlainInvalidOperation_IsNotDisguisedAsStorageFailure()
    {
        var failure = new InvalidOperationException("programming error");
        Assert.Same(failure, Assert.Throws<InvalidOperationException>(() => StorageErrors.Run<int>(() => throw failure)));
    }

    private sealed class ProviderException : DbException;
}
