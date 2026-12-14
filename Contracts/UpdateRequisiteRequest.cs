namespace Contracts;

public sealed record UpdateRequisiteRequest
{
    public IEnumerable<RequisiteDto> Requisite { get; init; } = [];
}