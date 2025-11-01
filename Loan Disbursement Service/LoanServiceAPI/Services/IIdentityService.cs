using LoanServiceAPI.Entities;


namespace LoanServiceAPI.Services
{
    public interface IIdentityService
    {
        Task<CustomerIdentity> CreateOtpAsync(Guid customerId, string phone);
        Task<CustomerIdentity> VerifyOtpAsync(Guid identityId, string code);
    }
}