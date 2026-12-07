namespace TP1_ASP_Core.ViewModels;

public record MovieListItemVm(string Name, string GenreName, bool IsAvailable);
public record GenreMovieCount(string GenreName, int Count);
public record MovieRentalCount(string MovieTitle, int RentalCount);
public record RentalHistoryItem(int RentalId, string MovieTitle, DateTime RentedAt);
public record CustomerIndexResult(List<CustomerRowViewModel> Rows, string Sql);