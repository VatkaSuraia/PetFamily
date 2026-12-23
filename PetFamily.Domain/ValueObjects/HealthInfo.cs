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
        if (!Enum.IsDefined(status) || status is not HealthStatus.Healthy and not HealthStatus.UnderTreatment)
            return Error.Validation("health.status.invalid", "Некорректный статус здоровья");
        

        if (status == HealthStatus.UnderTreatment)
        {
            if (string.IsNullOrWhiteSpace(description))
                return Result.Failure<HealthInfo, Error>(Error.Validation("health.description.invalid",
                    "Питомец на лечении. Описание не может быть пустым."));
            
            var trimDescription = description.Trim();
            
            if (trimDescription.Length > Constants.MaxDescriptionLength)
                return Error.Validation("health.description.invalid", 
                    $"Описание должно быть не более {Constants.MaxDescriptionLength} символов");
            
            return Result.Success<HealthInfo, Error>(new HealthInfo(status, trimDescription));
        }
        
        if (string.IsNullOrWhiteSpace(description) == false)
        {
            var trimDescription = description.Trim();
                
            if (trimDescription.Length > Constants.MaxDescriptionLength)
                return Error.Validation("health.description.invalid",
                    $"Описание должно быть не более {Constants.MaxDescriptionLength} символов");
                
            return Result.Success<HealthInfo, Error>(new HealthInfo(status, trimDescription));
        }
        return Result.Success<HealthInfo, Error>(new HealthInfo(status, string.Empty));
    }
}