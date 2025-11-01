namespace LoanServiceAPI.DTOs
{
    public record PagedResponse<T>(IEnumerable<T> Items, int Total);
}