namespace Contracts;

public sealed record SocialNetworkDto(string Name, string Link);
public sealed record RequisiteDto(string Name, string Description);

public record CreateVolunteerRequest
{
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    
    public string? MiddleName { get; init; }
    public required string Email { get; init; }
    public required string PhoneNumber { get; init; }
    public int ExperienceYears { get; init; }
    public string? Description { get; init; }
    public IEnumerable<SocialNetworkDto> SocialNetworks { get; init; } = [];
    public IEnumerable<RequisiteDto> Requisite { get; init; } = [];

}

public sealed record CreateVolunteerResponse(Guid Id);
public sealed record VolunteerResponse(Guid Id, string FirstName, string LastName, string? MiddleName,
    string Email, string PhoneNumber, int ExperienceYears, string? Description,
    IReadOnlyList<SocialNetworkDto> SocialNetworks, IReadOnlyList<RequisiteDto> Requisite);
public sealed record ErrorResponse(string Code, string Message);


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

public sealed record UpdateRequisiteRequest
{
    public IEnumerable<RequisiteDto> Requisite { get; init; } = [];
}

public sealed record UpdateSocialNetworksRequest
{
    public IEnumerable<SocialNetworkDto> SocialNetworks { get; init; } = []; //можно сказать что это очистка
}

