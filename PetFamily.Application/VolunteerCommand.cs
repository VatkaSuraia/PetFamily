using Contracts;

namespace PetFamily.Application;

public sealed record CreateVolunteerCommand(CreateVolunteerRequest Request);
public sealed record UpdateMainInfoCommand(Guid VolunteerId, UpdateMainInfoRequest Request);
public sealed record UpdateSocialNetworksCommand(Guid VolunteerId, UpdateSocialNetworksRequest Request);
public sealed record UpdateRequisiteCommand(Guid VolunteerId, UpdateRequisiteRequest Request);

public sealed record DeleteVolunteerCommand(Guid VolunteerId);

public sealed record RestoreVolunteerCommand(Guid VolunteerId);

/*public sealed record HardDeleteVolunteerCommand(Guid VolunteerId);*/
