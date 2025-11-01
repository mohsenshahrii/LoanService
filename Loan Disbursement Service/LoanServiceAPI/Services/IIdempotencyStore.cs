namespace LoanServiceAPI.Services
{
    public interface IIdempotencyStore
    {
        Task<bool> TryRegisterAsync(string key);
    }
}