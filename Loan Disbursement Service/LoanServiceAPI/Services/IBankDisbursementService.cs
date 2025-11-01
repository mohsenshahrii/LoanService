namespace LoanServiceAPI.Services
{
    public record BankDisbursementResult(bool Success, string? Reference, string? ErrorMessage);
    public record BankPaymentRequest(string Iban, decimal Amount, string Reference);


    public interface IBankDisbursementService
    {
        Task<BankDisbursementResult> DisburseAsync(string idempotencyKey, BankPaymentRequest req, CancellationToken ct = default);
    }
}