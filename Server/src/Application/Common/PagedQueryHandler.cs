using AutoMapper;
using MediatR;
using Server.Application.Interfaces;

namespace Server.Application.Common;

public abstract class PagedQueryHandler<TEntity, TQuery, TDto> : IRequestHandler<TQuery, Result<PagedResult<TDto>>>
    where TQuery : class, IPagedRequest, IRequest<Result<PagedResult<TDto>>>
{
    private readonly IMapper _mapper;

    protected PagedQueryHandler(IMapper mapper) => _mapper = mapper;

    protected abstract Task<PagedResult<TEntity>> GetPagedAsync(
        TQuery request, CancellationToken cancellationToken);

    public async Task<Result<PagedResult<TDto>>> Handle( TQuery request, CancellationToken cancellationToken)
    {
        var paged = await GetPagedAsync(request, cancellationToken);
        var mappedItems = _mapper.Map<List<TDto>>(paged.Items);
        return Result<PagedResult<TDto>>.Success(
            new PagedResult<TDto>(mappedItems, paged.TotalCount, paged.PageNumber, paged.PageSize));
    }
}