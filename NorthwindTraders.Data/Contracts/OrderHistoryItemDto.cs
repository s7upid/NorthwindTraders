namespace NorthwindTraders.Data.Contracts;

public sealed record OrderHistoryItemDto(
    int OrderId,
    DateTime? OrderDate,
    decimal TotalValue,
    int ProductLineCount);
