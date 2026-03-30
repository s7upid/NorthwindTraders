namespace NorthwindTraders.Data.Dtos;

public sealed record OrderHistoryItemDto(
    int OrderId,
    DateTime? OrderDate,
    decimal TotalValue,
    int ProductLineCount);
