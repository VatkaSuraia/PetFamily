using Contracts;
using Microsoft.AspNetCore.Mvc;
using PetFamily.Application;
using PetFamily.Domain.Shared;

namespace PetFamily.Web.Controllers;

[ApiController]
[Route("volunteers")]
public sealed class VolunteersController(VolunteerService service) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(CreateVolunteerRequest request, CancellationToken ct)
    {
        var result = await service.CreateAsync(new CreateVolunteerCommand(request), ct);
        return result.IsSuccess
            ? Ok(new CreateVolunteerResponse(result.Value))
            : result.Error.ToActionResult();
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await service.GetByIdAsync(id, ct);
        return result.IsSuccess
            ? Ok(result.Value)
            : result.Error.ToActionResult();
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
    {
        var result = await service.GetPagedAsync(page, pageSize, ct);
        return result.IsSuccess
            ? Ok(result.Value)
            : result.Error.ToActionResult();
    }
    
    [HttpPut("{id:guid}/main-info")]
    public async Task<IActionResult> UpdateMainInfo(Guid id, UpdateMainInfoRequest request, CancellationToken ct)
    {
        var result = await service.UpdateMainInfoAsync(new UpdateMainInfoCommand(id, request), ct);
        return result.IsSuccess
            ? Ok()
            : result.Error.ToActionResult();
    }

    [HttpPut("{id:guid}/social-networks")]
    public async Task<IActionResult> UpdateSocialNetworks(Guid id, UpdateSocialNetworksRequest request, CancellationToken ct)
    {
        var result = await service.UpdateSocialNetworksAsync(new UpdateSocialNetworksCommand(id, request), ct);
        return result.IsSuccess
            ? Ok()
            : result.Error.ToActionResult();
    }

    [HttpPut("{id:guid}/requisites")]
    public async Task<IActionResult> UpdateRequisite(Guid id, UpdateRequisiteRequest request, CancellationToken ct)
    {
        var result = await service.UpdateRequisiteAsync(new UpdateRequisiteCommand(id, request), ct);
        return result.IsSuccess
            ? Ok()
            : result.Error.ToActionResult();
    }

    [HttpPost("{id:guid}/restore")]
    public async Task<IActionResult> Restore(Guid id, CancellationToken ct)
    {
        var result = await service.RestoreAsync(new RestoreVolunteerCommand(id), ct);
        return result.IsSuccess
            ? Ok()
            : result.Error.ToActionResult();
    }
    
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var result = await service.SoftDeleteAsync(new DeleteVolunteerCommand(id), ct);
        return result.IsSuccess
            ? Ok()
            : result.Error.ToActionResult();
    }
    
    /*[HttpDelete("{id:guid}/hard")]
    public async Task<IActionResult> HardDelete(Guid id, CancellationToken ct)
    {
        var result = await service.HardDeleteAsync(new HardDeleteVolunteerCommand(id), ct);
        return result.IsSuccess
            ? Ok()
            : NotFound(new ErrorResponse(result.Error.Code, result.Error.Message));
    }*/
}