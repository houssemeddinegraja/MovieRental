namespace TP1_ASP_Core.ViewModels;

public record PagedResult<T>(List<T> Items, int TotalCount, int Page = 1);