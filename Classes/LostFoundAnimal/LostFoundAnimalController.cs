using CoracoesPeludos.Classes.Commands;
using CoracoesPeludos.Shared.Commands;

using Microsoft.AspNetCore.Mvc;

namespace CoracoesPeludos.Classes;

[Route("api/lostfound")]
[ApiController]
[Produces("application/json")]
public class LostFoundAnimalController(LostFoundAnimalHandler handler) : Controller
{
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ICommandResult), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById([FromRoute] Guid id)
    {
        var result = await handler.GetById(id);
        if (!result.Success)
        {
            return NotFound(result);
        }

        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(ICommandResult), 201)]
    [ProducesResponseType(400)]
    public async Task<ICommandResult> Create([FromForm] CreateEditLostFoundAnimalCommand cmd)
    {
        return await handler.Create(cmd);
    }

    [HttpPut]
    [ProducesResponseType(typeof(ICommandResult), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(404)]
    public async Task<ICommandResult> Update([FromForm] CreateEditLostFoundAnimalCommand cmd)
    {
        return await handler.Update(cmd);
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(ICommandResult), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(500)]
    public async Task<ICommandResult> Delete([FromRoute] Guid id)
    {
        return await handler.Delete(id);
    }

    [HttpGet("paginated")]
    [ProducesResponseType(typeof(ICommandResult), 200)]
    public async Task<ICommandResult> GetPaginate([FromQuery] PaginationLostFoundParams paginationParams)
    {
        return await handler.GetPaginate(paginationParams);
    }

    [HttpPatch("{id}/status")]
    [ProducesResponseType(typeof(ICommandResult), 200)]
    [ProducesResponseType(404)]
    public async Task<ICommandResult> ChangeStatus([FromRoute] Guid id, [FromQuery] string status)
    {
        return await handler.ChangeStatus(id, status);
    }
}
