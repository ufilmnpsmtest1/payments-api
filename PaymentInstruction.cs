namespace Contoso.PaymentsApi;

public sealed record PaymentInstruction(
    string Payer,
    string Payee,
    decimal Amount,
    string Currency);

public sealed record StoredPaymentInstruction(
    Guid Id,
    PaymentInstruction Instruction,
    DateTimeOffset ReceivedUtc,
    string Status);
