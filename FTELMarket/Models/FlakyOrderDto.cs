namespace FTELMarket.Models;

public record FlakyOrderPageDto(int Page, int PageSize, int Total, List<FlakyOrderDto> Items);

public record FlakyOrderDto(
    string Id,
    string OrderNumber,
    string CustomerId,
    DateTime CreatedAt,
    string Status,
    List<FlakyOrderLineDto> Lines,
    decimal Total);

public record FlakyOrderLineDto(
    string ProductId,
    string ProductReference,
    int Quantity,
    decimal UnitPrice);