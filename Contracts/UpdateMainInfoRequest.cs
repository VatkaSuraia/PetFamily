namespace Contracts;

public sealed record UpdateMainInfoRequest
{
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public string? MiddleName { get; init; }
    public required string Email { get; init; }
    public required string PhoneNumber { get; init; }
    public required string Description { get; init; }
    public required int ExperienceYears { get; init; }
}