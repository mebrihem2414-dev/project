using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using VoiceErp.Application.Abstractions;
using VoiceErp.Application.Orchestration;
using VoiceErp.Infrastructure.Ai;
using VoiceErp.Infrastructure.Auditing;
using VoiceErp.Infrastructure.Erp;
using VoiceErp.Infrastructure.Persistence;
using VoiceErp.Infrastructure.Security;
using VoiceErp.Infrastructure.Verification;
using VoiceErp.Tools.Catalog;
using VoiceErp.Tools.Tools;

namespace VoiceErp.Tests;

public class OrchestratorTests
{
    private static (ConversationOrchestrator orchestrator, Guid conversationId) Build(TestTenantContext tenant)
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        var options = new DbContextOptionsBuilder<VoiceErpDbContext>().UseSqlite(connection).Options;
        var db = new VoiceErpDbContext(options);
        db.Database.EnsureCreated();

        var erp = new FakeErpDataSource();
        var tools = new IAssistantTool[] { new BranchSalesTool(erp, TimeProvider.System), new LowStockTool(erp) };
        var store = new EfConversationStore(db, tenant);
        var conversation = store.CreateAsync(tenant.UserId, tenant.Locale, CancellationToken.None).GetAwaiter().GetResult();

        var orchestrator = new ConversationOrchestrator(
            tenant,
            new DeterministicLlmClient(),
            new ToolCatalog(tools),
            new PolicyGate(),
            new ResponseVerifier(),
            store,
            new HashChainedAuditLog(db),
            erp);

        return (orchestrator, conversation.Id);
    }

    [Fact]
    public async Task Answers_a_sales_question_with_the_erp_figure()
    {
        var tenant = new TestTenantContext();
        var (orchestrator, conversationId) = Build(tenant);

        var text = "";
        await foreach (var evt in orchestrator.HandleTextAsync(conversationId, "مبيعات فرع العريش النهاردة كام؟", CancellationToken.None))
        {
            if (evt is Application.Models.TextDelta delta) text += delta.Text;
        }

        Assert.Contains("18450", text);
        Assert.Contains("العريش", text);
    }

    [Fact]
    public async Task Asks_a_clarifying_question_when_the_branch_is_missing()
    {
        var tenant = new TestTenantContext();
        var (orchestrator, conversationId) = Build(tenant);

        var types = new List<string>();
        await foreach (var evt in orchestrator.HandleTextAsync(conversationId, "المبيعات كام النهاردة؟", CancellationToken.None))
            types.Add(evt.Type);

        Assert.Contains("ClarifyingQuestion", types);
    }

    [Fact]
    public async Task Denies_a_branch_outside_the_users_scope()
    {
        var tenant = new TestTenantContext();
        var (orchestrator, conversationId) = Build(tenant);

        var types = new List<string>();
        await foreach (var evt in orchestrator.HandleTextAsync(conversationId, "مبيعات فرع القاهرة النهاردة", CancellationToken.None))
            types.Add(evt.Type);

        Assert.Contains("Error", types);
        Assert.DoesNotContain("AnswerCompleted", types);
    }
}
