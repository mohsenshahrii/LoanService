namespace LoanServiceAPI.Services
{
    public class InMemoryIdempotencyStore : IIdempotencyStore
    {
        private readonly HashSet<string> _keys = new();
        private readonly SemaphoreSlim _lock = new(1, 1);


        public async Task<bool> TryRegisterAsync(string key)
        {
            await _lock.WaitAsync();
            try
            {
                if (_keys.Contains(key)) return false;
                _keys.Add(key);
                return true;
            }
            finally { _lock.Release(); }
        }
    }
}