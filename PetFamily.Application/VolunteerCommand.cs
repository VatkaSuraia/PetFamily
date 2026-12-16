using Contracts;

namespace PetFamily.Application;

public readonly record struct CreateVolunteerCommand(CreateVolunteerRequest Request);
public readonly record struct UpdateMainInfoCommand(Guid VolunteerId, UpdateMainInfoRequest Request);
public readonly record struct UpdateSocialNetworksCommand(Guid VolunteerId, UpdateSocialNetworksRequest Request);
public readonly record struct UpdateRequisiteCommand(Guid VolunteerId, UpdateRequisiteRequest Request);
public readonly record struct DeleteVolunteerCommand(Guid VolunteerId);
public readonly record struct RestoreVolunteerCommand(Guid VolunteerId);


/*public sealed record HardDeleteVolunteerCommand(Guid VolunteerId);*/
