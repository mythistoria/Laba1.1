using Contracts;
using System.Data.Common;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer;

internal static class StorageErrors
{
    public static T Run<T>(Func<T> operation)
    {
        try { return operation(); }
        catch (Exception ex) when (ex is DbException or DbUpdateException or IOException or
                                   UnauthorizedAccessException or TimeoutException ||
                                   ex is InvalidOperationException
                                   { InnerException: DbException or DbUpdateException or TimeoutException })
        {
            throw new DataAccessException("Не удалось выполнить операцию с хранилищем.", ex);
        }
    }
}
