using VoiceErp.Application.Abstractions;
using VoiceErp.Infrastructure.Security;

namespace VoiceErp.Tests;

public class PolicyGateTests
{
    private static readonly PolicyGate Gate = new();

    private static IAssistantTool Tool(string permission) => new StubTool(permission);

    [Fact]
    public void Denies_when_the_permission_is_missing()
    {
        var context = new TestTenantContext { Permissions = new HashSet<string> { "stock.read", "branch:ARISH" } };
        var decision = Gate.Check(context, Tool("sales.read"), """{"branchId":"ARISH"}""");
        Assert.False(decision.Allowed);
        Assert.Equal("AUTH_DENIED", decision.ReasonCode);
    }

    [Fact]
    public void Denies_a_branch_outside_scope()
    {
        var context = new TestTenantContext();
        var decision = Gate.Check(context, Tool("sales.read"), """{"branchId":"CAIRO"}""");
        Assert.False(decision.Allowed);
        Assert.Equal("SCOPE_DENIED", decision.ReasonCode);
    }

    [Fact]
    public void Allows_a_branch_inside_scope()
    {
        var context = new TestTenantContext();
        var decision = Gate.Check(context, Tool("sales.read"), """{"branchId":"ARISH"}""");
        Assert.True(decision.Allowed);
    }

    [Fact]
    public void Company_wide_user_reaches_every_branch()
    {
        var context = new TestTenantContext { CompanyWide = true };
        var decision = Gate.Check(context, Tool("sales.read"), """{"branchId":"CAIRO"}""");
        Assert.True(decision.Allowed);
    }

    private sealed class StubTool(string permission) : IAssistantTool
    {
        public string Name => "stub";
        public string Description => "stub";
        public string ArgumentsSchemaJson => "{}";
        public string RequiredPermission => permission;
        public Task<ToolOutcome> ExecuteAsync(ToolInvocation invocation, CancellationToken ct) =>
            Task.FromResult(new ToolOutcome(true, "{}", "stub"));
    }
}
