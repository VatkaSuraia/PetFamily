namespace Contracts;

public sealed record UpdateRequisiteRequest
{
    public IEnumerable<RequisiteDto> Requisites { get; init; } = [];
}