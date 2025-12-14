using CoracoesPeludos.Classes.User.Commands;
using CoracoesPeludos.Classes.User.DTO;
using CoracoesPeludos.Shared.Commands;

using Microsoft.AspNetCore.Mvc;

namespace CoracoesPeludos.Classes.User;

[ApiController]
[Route("api/admin/users")]
public class UserController(
    Userhandler handler,
    IUserManagementService userService,
    ILogger<UserController> logger)
    : ControllerBase
{
    private readonly ILogger<UserController> _logger = logger;

    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserDto dto)
    {
        var result = await userService.CreateUser(dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPut]
    public async Task<IActionResult> UpdateUser([FromBody] UpdateUserDto dto)
    {
        var result = await userService.UpdateUser(dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPut("permissions")]
    public async Task<IActionResult> UpdatePermissions([FromBody] UpdateUserPermissionsDto dto)
    {
        var result = await userService.UpdatePermissions(dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPut("status")]
    public async Task<IActionResult> ToggleUserStatus([FromBody] ToggleUserStatusDto dto)
    {
        var result = await userService.ToggleUserStatus(dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUser(Guid id)
    {
        var result = await userService.DeleteUser(id);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetUserById(Guid id)
    {
        var result = await userService.GetUserById(id);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllUsers([FromQuery] UserFilterDto filter)
    {
        var result = await userService.GetAllUsers(filter);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPost("{id}/resend-welcome")]
    public async Task<IActionResult> ResendWelcomeEmail(Guid id)
    {
        var result = await userService.ResendWelcomeEmail(id);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpGet("paginated")]
    [ProducesResponseType(typeof(ICommandResult), 200)]
    public async Task<ICommandResult> GetPaginate([FromQuery] PaginationUserParams paginationParams)
    {
        return await handler.GetPaginate(paginationParams);
    }
}
