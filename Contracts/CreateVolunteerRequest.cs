namespace Contracts;

public record CreateVolunteerRequest
{
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    
    public string? MiddleName { get; init; }
    public required string Email { get; init; }
    public required string PhoneNumber { get; init; }
    public required int ExperienceYears { get; init; }
    public required string? Description { get; init; }
    public IEnumerable<SocialNetworkDto> SocialNetworks { get; init; } = [];
    public IEnumerable<RequisiteDto> Requisites { get; init; } = [];

}