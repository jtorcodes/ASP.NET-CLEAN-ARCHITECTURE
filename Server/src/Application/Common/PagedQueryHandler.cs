using Server.Application.Interfaces;

namespace Server.Application.Common;

public abstract class PagedQueryHandler<TEntity, TQuery, TDto> : IRequestHandler<TQuery, Result<PagedResult<TDto>>>
    where TQuery : class, IPagedRequest, IRequest<Result<PagedResult<TDto>>>
{
    protected abstract Task<PagedResult<TEntity>> GetPagedAsync(
        TQuery request, CancellationToken token);

    protected abstract TDto Map(TEntity entity);

    public async Task<Result<PagedResult<TDto>>> Handle(TQuery request, CancellationToken token)
    {
        var paged = await GetPagedAsync(request, token);
        var mappedItems = paged.Items.Select(Map).ToList();
        return Result<PagedResult<TDto>>.Success(
            new PagedResult<TDto>(mappedItems, paged.TotalCount, paged.PageNumber, paged.PageSize));
    }
}