using Microsoft.EntityFrameworkCore;
using VoiceErp.Api.Hosting;
using VoiceErp.Application.Abstractions;
using VoiceErp.Application.Models;
using VoiceErp.Application.Orchestration;
using VoiceErp.Application.Routing;
using VoiceErp.Infrastructure.Ai;
using VoiceErp.Infrastructure.Auditing;
using VoiceErp.Infrastructure.Erp;
using VoiceErp.Infrastructure.Persistence;
using VoiceErp.Infrastructure.Security;
using VoiceErp.Infrastructure.Verification;
using VoiceErp.Tools.Catalog;
using VoiceErp.Tools.Tools;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ITenantContext, HeaderTenantContext>();
builder.Services.AddScoped<ConversationOrchestrator>();

builder.Services.AddDbContext<VoiceErpDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("System") ?? "Data Source=voiceerp.db"));

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<IErpDataSource, FakeErpDataSource>();
var llamaOptions = builder.Configuration.GetSection("Llm").Get<LlamaOptions>() ?? new LlamaOptions();
builder.Services.AddSingleton(llamaOptions);

builder.Services.AddSingleton<IBranchDirectory, FakeBranchDirectory>();
builder.Services.AddSingleton<FastRouter>();

var mode = builder.Configuration["Llm:Mode"] ?? "Offline";

if (string.Equals(mode, "Offline", StringComparison.OrdinalIgnoreCase))
{
    builder.Services.AddScoped<ILlmClient, DeterministicLlmClient>();
}
else
{
    builder.Services.AddHttpClient<LlamaServerClient>(client =>
    {
        client.BaseAddress = new Uri(llamaOptions.BaseAddress);
        client.Timeout = TimeSpan.FromSeconds(llamaOptions.RequestTimeoutSeconds);
    });

    if (string.Equals(mode, "Hybrid", StringComparison.OrdinalIgnoreCase))
    {
        // Fast deterministic router for the known shapes, model only for the long tail.
        builder.Services.AddScoped<ILlmClient>(sp => new HybridLlmClient(
            sp.GetRequiredService<FastRouter>(),
            sp.GetRequiredService<IBranchDirectory>(),
            sp.GetRequiredService<LlamaServerClient>()));
    }
    else
    {
        builder.Services.AddScoped<ILlmClient>(sp => sp.GetRequiredService<LlamaServerClient>());
    }
}
builder.Services.AddScoped<IPolicyGate, PolicyGate>();
builder.Services.AddScoped<IResponseVerifier, ResponseVerifier>();
builder.Services.AddScoped<IAuditLog, HashChainedAuditLog>();
builder.Services.AddScoped<IConversationStore, EfConversationStore>();

builder.Services.AddScoped<IAssistantTool, BranchSalesTool>();
builder.Services.AddScoped<IAssistantTool, LowStockTool>();
builder.Services.AddScoped<IToolCatalog, ToolCatalog>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<VoiceErpDbContext>();
    db.Database.EnsureCreated();
}

app.MapOpenApi();

app.MapGet("/health/live", () => Results.Ok(new { status = "live" }));
app.MapGet("/health/ready", () => Results.Ok(new { status = "ready" }));

app.MapPost("/api/v1/conversations", async (IConversationStore store, ITenantContext tenant, CancellationToken ct) =>
{
    if (tenant.TenantId == Guid.Empty) return Results.Problem("Missing X-Tenant-Id", statusCode: 401);
    var conversation = await store.CreateAsync(tenant.UserId, tenant.Locale, ct);
    return Results.Ok(new { id = conversation.Id });
});

app.MapPost("/api/v1/conversations/{id:guid}/messages", async (
    Guid id, MessageRequest request, ConversationOrchestrator orchestrator, HttpContext http, CancellationToken ct) =>
{
    http.Response.Headers.ContentType = "text/event-stream";

    await foreach (var evt in orchestrator.HandleTextAsync(id, request.Text, ct))
    {
        await http.Response.WriteAsync($"event: {evt.Type}\ndata: {System.Text.Json.JsonSerializer.Serialize(evt, evt.GetType())}\n\n", ct);
        await http.Response.Body.FlushAsync(ct);
    }
});

app.Run();

public sealed record MessageRequest(string Text);

public partial class Program;
