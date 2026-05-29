using Server.Domain.Enums;

namespace Server.Application.Interfaces;

public interface IPagedRequest
{
    int Skip { get; }
    int Take { get; }
    string? SearchValue { get; }
    string? SortBy { get; }
    SortDirection SortDirection { get; }
}