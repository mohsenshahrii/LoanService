using LoanServiceAPI.Data;
using LoanServiceAPI.DTOs;
using LoanServiceAPI.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace LoanServiceAPI.Controllers
{
    [ApiController]
    [Route("api/loan/applications")]
    public class LoanApplicationsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public LoanApplicationsController(AppDbContext db) { _db = db; }


        [HttpPost]
        public async Task<IActionResult> Create(CreateLoanApplicationDto dto)
        {
            var app = new LoanApplication { LoanPlanId = dto.LoanPlanId, RequestedAmount = dto.RequestedAmount, TermMonths = dto.TermMonths };
            _db.LoanApplications.Add(app);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = app.Id }, app);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var a = await _db.LoanApplications.Include(x => x.LoanPlan).FirstOrDefaultAsync(x => x.Id == id);
            if (a == null) return NotFound();
            return Ok(a);
        }


        [HttpPut("{id}/submit")]
        public async Task<IActionResult> Submit(Guid id)
        {
            var a = await _db.LoanApplications.FindAsync(id);
            if (a == null) return NotFound();
            a.Status = ApplicationStatus.Submitted;
            a.CreatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return Ok(a);
        }


        [HttpPost("{id}/approve")]
        public async Task<IActionResult> Approve(Guid id)
        {
            var a = await _db.LoanApplications.FindAsync(id);
            if (a == null) return NotFound();
            a.Status = ApplicationStatus.Approved;
            // create loan
            var loan = new Loan { ApplicationId = a.Id, Principal = a.RequestedAmount, InterestRate = a.LoanPlan?.InterestRateAnnual ?? 0.18m, TermMonths = a.TermMonths, OutstandingBalance = a.RequestedAmount };
            _db.Loans.Add(loan);
            await _db.SaveChangesAsync();
            return Ok(loan);
        }
    }
}