namespace LoanServiceAPI.Services
{
    public interface IEncryptionService
    {
        string Protect(string plain);
        string Unprotect(string cipher);
    }
}