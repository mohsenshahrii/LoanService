using LoanServiceAPI.Data;
using LoanServiceAPI.DTOs;
using LoanServiceAPI.Entities;
using LoanServiceAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace LoanServiceAPI.Controllers
{
    [ApiController]
    [Route("api/customers")]
    public class CustomersController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IEncryptionService _enc;
        private readonly IIdentityService _identity;
        public CustomersController(AppDbContext db, IEncryptionService enc, IIdentityService identity) { _db = db; _enc = enc; _identity = identity; }


        [HttpPost]
        public async Task<IActionResult> Create(CreateCustomerDto dto)
        {
            var existing = await _db.Customers.FirstOrDefaultAsync(c => c.PhoneNumber == dto.PhoneNumber);
            if (existing != null) return Conflict("phone already registered");
            var c = new Customer { FullName = dto.FullName, PhoneNumber = dto.PhoneNumber, Email = dto.Email, NationalId = dto.NationalId };
            _db.Customers.Add(c);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = c.Id }, c);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var c = await _db.Customers.Include(x => x.Accounts).Include(x => x.Identities).FirstOrDefaultAsync(x => x.Id == id);
            if (c == null) return NotFound();
            return Ok(c);
        }


        [HttpPost("{id}/accounts")]
        public async Task<IActionResult> AddAccount(Guid id, CreateAccountDto dto)
        {
            var c = await _db.Customers.FindAsync(id);
            if (c == null) return NotFound();
            var acc = new Account { CustomerId = id, BankName = dto.BankName, EncryptedIban = _enc.Protect(dto.Iban), IsPrimary = dto.IsPrimary, Verified = false };
            _db.Accounts.Add(acc);
            await _db.SaveChangesAsync();
            return Ok(acc);
        }


        [HttpPost("{id}/otp")]
        public async Task<IActionResult> RequestOtp(Guid id)
        {
            var c = await _db.Customers.FindAsync(id);
            if (c == null) return NotFound();
            var ident = await _identity.CreateOtpAsync(id, c.PhoneNumber);
            return Ok(ident);
        }


        [HttpPost("identities/{identityId}/verify-otp")]
        public async Task<IActionResult> VerifyOtp(Guid identityId, [FromQuery] string code)
        {
            var ident = await _identity.VerifyOtpAsync(identityId, code);
            return Ok(ident);
        }
    }
}