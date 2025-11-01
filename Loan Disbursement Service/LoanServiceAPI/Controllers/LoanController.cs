using LoanServiceAPI.Data;
using LoanServiceAPI.DTOs;
using LoanServiceAPI.Entities;
using LoanServiceAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;


namespace LoanServiceAPI.Controllers
{
    [ApiController]
    [Route("api/loan")]
    public class LoanController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IBankDisbursementService _bank;
        private readonly IIdempotencyStore _idempo;
        private readonly IEncryptionService _enc;


        public LoanController(AppDbContext db, IBankDisbursementService bank, IIdempotencyStore idempo, IEncryptionService enc)
        {
            _db = db; _bank = bank; _idempo = idempo; _enc = enc;
        }


        [HttpPost("{loanId}/disburse")]
        public async Task<IActionResult> Disburse(Guid loanId, DisburseDto dto)
        {
            var loan = await _db.Loans.Include(l => l.Application).FirstOrDefaultAsync(l => l.Id == loanId);
            if (loan == null) return NotFound();


            // Check idempotency registration
            var registered = await _idempo.TryRegisterAsync(dto.IdempotencyKey);
            if (!registered)
            {
                return Conflict(new { message = "Duplicate idempotency key - operation already submitted" });
            }


            // Find destination account
            var account = await _db.Accounts.FindAsync(dto.DestinationAccountId);
            if (account == null) return BadRequest("destination account not found");
            var iban = _enc.Unprotect(account.EncryptedIban);


            // create disbursement record
            var dis = new Disbursement { LoanId = loanId, Amount = dto.Amount, IdempotencyKey = dto.IdempotencyKey, Status = DisbursementStatus.Pending };
            _db.Disbursements.Add(dis);
            await _db.SaveChangesAsync();


            // call internal bank service
            var bankReq = new BankPaymentRequest(iban, dto.Amount, dis.Id.ToString());
            var result = await _bank.DisburseAsync(dto.IdempotencyKey, bankReq);


            dis.ResponseJson = JsonSerializer.Serialize(result);
            dis.Status = result.Success ? DisbursementStatus.Success : DisbursementStatus.Failed;
            dis.ExternalReference = result.Reference;
            await _db.SaveChangesAsync();


            // Audit
            _db.AuditLogs.Add(new AuditLog { EntityType = "Disbursement", EntityId = dis.Id.ToString(), Action = result.Success ? "Disbursed" : "DisbursementFailed", RequestPayload = JsonSerializer.Serialize(bankReq), ResponsePayload = JsonSerializer.Serialize(result) });
            await _db.SaveChangesAsync();


            if (!result.Success) return StatusCode(502, new { message = "bank disbursement failed", details = result.ErrorMessage });
            return Ok(dis);
        }


        [HttpGet("{loanId}/disbursements")]
        public async Task<IActionResult> GetDisbursements(Guid loanId)
        {
            var items = await _db.Disbursements.Where(d => d.LoanId == loanId).ToListAsync();
            return Ok(items);
        }
    }
}