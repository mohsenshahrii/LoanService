namespace LoanServiceAPI.DTOs
{
    public record CreateCustomerDto(string FullName, string PhoneNumber, string? Email = null, string? NationalId = null);
    public record CreateAccountDto(string BankName, string Iban, bool IsPrimary = true);
    public record CreateLoanApplicationDto(int LoanPlanId, decimal RequestedAmount, int TermMonths);
    public record SubmitApplicationDto();
    public record DisburseDto(decimal Amount, string IdempotencyKey, Guid DestinationAccountId);
}