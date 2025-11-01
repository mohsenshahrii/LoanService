using System.Text.Json;


namespace LoanServiceAPI.Services
{
    // Mock internal bank disbursement - replace with real banking integration
    public class BankDisbursementService : IBankDisbursementService
    {
        private readonly ILogger<BankDisbursementService> _log;
        public BankDisbursementService(ILogger<BankDisbursementService> log) { _log = log; }


        public Task<BankDisbursementResult> DisburseAsync(string idempotencyKey, BankPaymentRequest req, CancellationToken ct = default)
        {
            // NOTE: this mock simulates success for amounts less than 10 million and fails otherwise.
            _log.LogInformation("Disburse called idempotency={key} amount={amt} to={iban}", idempotencyKey, req.Amount, req.Iban);
            if (req.Amount <= 10000000m)
            {
                var refId = Guid.NewGuid().ToString();
                var payload = JsonSerializer.Serialize(new { status = "OK", reference = refId });
                return Task.FromResult(new BankDisbursementResult(true, refId, null));
            }
            else
            {
                return Task.FromResult(new BankDisbursementResult(false, null, "Amount exceeds single-disbursement limit"));
            }
        }
    }
}