using LoanServiceAPI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace LoanServiceAPI.Controllers
{
    [ApiController]
    [Route("api/loan/plans")]
    public class LoanPlansController : ControllerBase
    {
        private readonly AppDbContext _db;
        public LoanPlansController(AppDbContext db) { _db = db; }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var plans = await _db.LoanPlans.ToListAsync();
            return Ok(plans);
        }
    }
}