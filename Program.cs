using Contoso.PaymentsApi;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog();
builder.Services.AddSingleton<PaymentInstructionStore>();

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapPost("/payments", (PaymentInstruction instruction, PaymentInstructionStore store) =>
{
    if (!CurrencyCodes.IsKnown(instruction.Currency))
    {
        return Results.Problem(
            title: "Unknown currency.",
            statusCode: StatusCodes.Status400BadRequest);
    }

    var stored = store.Add(instruction);

    return Results.Created($"/payments/{stored.Id}", stored);
});

app.MapGet("/payments/{id:guid}", (Guid id, PaymentInstructionStore store) =>
    store.Find(id) is { } found
        ? Results.Ok(found)
        : Results.NotFound());

app.Run();
