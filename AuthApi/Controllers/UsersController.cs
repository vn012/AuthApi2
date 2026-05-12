using Application.DTOs.Common;
using Application.DTOs.Users.Requests;
using Application.DTOs.Users.Responses;
using Application.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace AuthApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly IValidator<CreateUserRequest> _createValidator;
    private readonly IValidator<UpdateUserRequest> _updateValidator;

    public UsersController(
        IUserService userService,
        IValidator<CreateUserRequest> createValidator,
        IValidator<UpdateUserRequest> updateValidator)
    {
        _userService = userService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    #region GET

    //Get by ID
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(SuccessResponse<UserResponseDTO>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetById([FromRoute] int id, CancellationToken cancellationToken)
    {
        var result = await _userService.GetByIdAsync(id, cancellationToken);
        return Ok(SuccessResponse<UserResponseDTO>.Create(result, "Usuário encontrado com sucesso."));
    }

    //Get all paged
    [HttpGet]
    [ProducesResponseType(typeof(SuccessResponse<PagedUserResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPaged([FromQuery] int page = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var result = await _userService.GetPagedAsync(page, pageSize, cancellationToken);
        return Ok(SuccessResponse<PagedUserResponse>.Create(result, "Usuários listados com sucesso."));
    }

    #endregion

    [HttpPost]
    [ProducesResponseType(typeof(SuccessResponse<UserResponseDTO>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateUserRequest request, CancellationToken cancellationToken)
    {
        await _createValidator.ValidateAndThrowAsync(request, cancellationToken);
        var result = await _userService.CreateAsync(request, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = result.Id }, SuccessResponse<UserResponseDTO>.Create(result, "Usuário criado com sucesso."));
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(SuccessResponse<UserResponseDTO>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateUserRequest request, CancellationToken cancellationToken)
    {
        await _updateValidator.ValidateAndThrowAsync(request, cancellationToken);
        var result = await _userService.UpdateAsync(id, request, cancellationToken);

        return Ok(SuccessResponse<UserResponseDTO>.Create(result, "Usuário atualizado com sucesso."));
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(SuccessResponse<object>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken)
    {
        await _userService.SoftDeleteAsync(id, cancellationToken);
        return Ok(SuccessResponse<object>.Create(null, "Usuário desativado com sucesso."));
    }
}
