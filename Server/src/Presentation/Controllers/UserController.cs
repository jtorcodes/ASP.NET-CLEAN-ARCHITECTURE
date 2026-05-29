using MediatR;
using Microsoft.AspNetCore.Mvc;
using Server.Application.Features.Users.Commands.CreateUser;
using Server.Application.Features.Users.Commands.UpdateUser;
using Server.Application.Features.Users.Queries.GetUserById;
using Server.Application.Features.Users.Queries.GetUsers;
using Server.Presentation.Extensions;

namespace Server.Presentation.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserController : ControllerBase
{
    private readonly ISender _mediator;

    public UserController(ISender mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([AsParameters] GetUsersQuery query, CancellationToken token)
        => (await _mediator.Send(query, token)).ToActionResult();

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken token)
        => (await _mediator.Send(new GetUserByIdQuery(id), token)).ToActionResult();

    [HttpPost]
    public async Task<IActionResult> Create(CreateUserCommand request, CancellationToken token)
        => (await _mediator.Send(request, token)).ToActionResult();

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateUserCommand request, CancellationToken token)
        => (await _mediator.Send(request with { Id = id }, token)).ToActionResult();
}