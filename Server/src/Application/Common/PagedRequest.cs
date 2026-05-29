using MediatR;
using Server.Application.Interfaces;
using Server.Domain.Enums;

namespace Server.Application.Common;

public record PagedRequest(
    int Skip = 0,
    int Take = 10,
    string? SearchValue = null,
    string? SortBy = null,
    SortDirection SortDirection = SortDirection.Asc
) : IPagedRequest;

public abstract record PagedQuery<TDto>(
    int Skip = 0,
    int Take = 10,
    string? SearchValue = null,
    string? SortBy = null,
    SortDirection SortDirection = SortDirection.Asc
) : IPagedRequest, IRequest<Result<PagedResult<TDto>>>;