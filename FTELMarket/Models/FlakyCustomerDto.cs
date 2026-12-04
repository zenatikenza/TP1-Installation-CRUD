namespace FTELMarket.Models;

public record FlakyCustomerPageDto(int Page, int PageSize, int Total, List<FlakyCustomerDto> Items);

public record FlakyCustomerDto(string Id, string FirstName, string LastName, string Email, string City);