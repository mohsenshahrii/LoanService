using LoanServiceAPI.Data;
using LoanServiceAPI.Entities;
using Microsoft.EntityFrameworkCore;


namespace LoanServiceAPI.Services
{
    // Very simple OTP mock for demo - replace with real SMS provider
    public class IdentityService : IIdentityService
    {
        private readonly AppDbContext _db;
        public IdentityService(AppDbContext db) { _db = db; }


        public async Task<CustomerIdentity> CreateOtpAsync(Guid customerId, string phone)
        {
            var identity = new CustomerIdentity
            {
                CustomerId = customerId,
                Type = IdentityType.OTP,
                Status = IdentityStatus.Pending,
                ProviderResponseJson = System.Text.Json.JsonSerializer.Serialize(new { sentTo = phone, code = "1234" })
            };
            _db.CustomerIdentities.Add(identity);
            await _db.SaveChangesAsync();
            return identity;
        }


        public async Task<CustomerIdentity> VerifyOtpAsync(Guid identityId, string code)
        {
            var id = await _db.CustomerIdentities.FindAsync(identityId);
            if (id == null) throw new Exception("identity not found");
            // Mock: any code "1234" passes
            if (code == "1234")
            {
                id.Status = IdentityStatus.Verified;
                id.VerifiedAt = DateTime.UtcNow;
            }
            else
            {
                id.Status = IdentityStatus.Failed;
            }
            await _db.SaveChangesAsync();
            return id;
        }
    }
}