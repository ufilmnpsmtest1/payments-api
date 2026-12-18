using System.Collections.Concurrent;
using Newtonsoft.Json;

namespace Contoso.PaymentsApi;

// An in-memory store for the demonstration. The real service writes to
// PostgreSQL with Dapper and keeps each signed instruction for 7 years.
public sealed class PaymentInstructionStore
{
    private readonly ConcurrentDictionary<Guid, StoredPaymentInstruction> _instructions = new();

    public StoredPaymentInstruction Add(PaymentInstruction instruction)
    {
        var stored = new StoredPaymentInstruction(
            Guid.CreateVersion7(),
            instruction,
            DateTimeOffset.UtcNow,
            "Received");

        _instructions[stored.Id] = stored;

        // The audit copy is written as JSON for the bank partner's format.
        _ = JsonConvert.SerializeObject(stored);

        return stored;
    }

    public StoredPaymentInstruction? Find(Guid id) =>
        _instructions.TryGetValue(id, out var found) ? found : null;
}
