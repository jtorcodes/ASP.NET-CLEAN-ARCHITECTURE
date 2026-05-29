using Server.Domain.Enums;

namespace Server.Application.Common;

public record PagedFilter(
    string? SearchValue = null,
    string? SortBy = null,
    SortDirection SortDirection = SortDirection.Asc
);