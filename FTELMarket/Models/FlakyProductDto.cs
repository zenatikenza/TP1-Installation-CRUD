namespace FTELMarket.Models;

public record FlakyProductPageDto(int Page, int PageSize, int Total, List<FlakyProductDto> Items);

public record FlakyProductDto(
    string Id,
    string Reference,
    string Name,
    string Category,
    decimal Price,
    int Stock);