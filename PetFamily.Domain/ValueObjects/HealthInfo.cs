using CSharpFunctionalExtensions;
using PetFamily.Domain.Enums;
using PetFamily.Domain.Shared;

namespace PetFamily.Domain.ValueObjects;

public sealed record  HealthInfo
{
    private HealthInfo() { }
    
    public HealthStatus Status { get; }
    public string Description { get; }

    private HealthInfo(HealthStatus status, string description)
    {
        Status = status;
        Description = description;
    }
    
    public static Result<HealthInfo, Error> Create(HealthStatus status, string? description)
    {
        if (!Enum.IsDefined(status))
            return Error.Validation("health.status.invalid", "Некорректный статус здоровья");
        
        if(description == null)
            description = string.Empty;
        description = description.Trim();
        
        if(description.Length > Constants.MaxDescriptionLength)
            return Error.Validation("health.description.invalid", $"Описание должно быть не более {Constants.MaxDescriptionLength} символов");

        return Result.Success<HealthInfo, Error>(new HealthInfo(status, description));
    }
}