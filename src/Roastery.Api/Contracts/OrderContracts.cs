using System.ComponentModel.DataAnnotations;

namespace Roastery.Api.Contracts;

public record OrderLineRequest(
    [property: Range(1, int.MaxValue)] int ProductId,
    [property: Range(1, 50)] int Quantity);

public record CreateOrderRequest(
    [property: Required, MinLength(1)] List<OrderLineRequest> Lines) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Lines is not null && Lines.GroupBy(l => l.ProductId).Any(g => g.Count() > 1))
            yield return new ValidationResult("Each product may appear only once.", [nameof(Lines)]);
    }
}

public record ChangeOrderStatusRequest([property: Required] string Status);

public record OrderLineDto(int ProductId, int Quantity, decimal UnitPrice, decimal LineTotal);

public record OrderDto(int Id, int CustomerId, string Status, decimal Total, DateTimeOffset PlacedAt,
                       IReadOnlyList<OrderLineDto> Lines);

public record OrderSummaryDto(int Id, int CustomerId, string Status, decimal Total, DateTimeOffset PlacedAt);

/// <summary>Query-string paging and filtering for the order list.</summary>
public record OrderQuery(int Page = 1, int PageSize = 20, string? Status = null);

public record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount);
