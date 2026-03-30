namespace NorthwindTraders.Tests.Shared.Models;

internal sealed record PagedResultJson<T>(T[] Items, int TotalCount, int Page, int PageSize);
