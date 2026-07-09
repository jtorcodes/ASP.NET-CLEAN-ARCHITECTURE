using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Server.Application.Features.Users.Commands.CreateUser;
using Server.Application.Features.Users.Commands.UpdateUser;
using Server.Application.Features.Users.Queries.GetUserById;
using Server.Application.Features.Users.Queries.GetUsers;
using Server.Application.Interfaces;
using Server.Presentation.Extensions;

namespace Server.Presentation.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class UserController : ControllerBase
{
    private readonly IRequestDispatcher _dispatcher;

    public UserController(IRequestDispatcher dispatcher)
    {
        _dispatcher = dispatcher;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetUsersQuery query, CancellationToken token)
        => (await _dispatcher.Dispatch(query, token)).ToActionResult();

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken token)
        => (await _dispatcher.Dispatch(new GetUserByIdQuery(id), token)).ToActionResult();

    [HttpPost]
    public async Task<IActionResult> Create(CreateUserCommand request, CancellationToken token)
        => (await _dispatcher.Dispatch(request, token)).ToActionResult();

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateUserCommand request, CancellationToken token)
        => (await _dispatcher.Dispatch(request with { Id = id }, token)).ToActionResult();
}