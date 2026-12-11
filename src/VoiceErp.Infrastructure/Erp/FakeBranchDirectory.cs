using VoiceErp.Application.Abstractions;

namespace VoiceErp.Infrastructure.Erp;

public sealed class FakeBranchDirectory : IBranchDirectory
{
    private static readonly BranchAlias[] Branches =
    [
        new("ARISH", ["العريش", "عريش", "arish", "el arish"]),
        new("CAIRO", ["القاهرة", "قاهرة", "cairo"]),
        new("ALEX", ["الإسكندرية", "الاسكندرية", "اسكندرية", "alex", "alexandria"])
    ];

    public Task<IReadOnlyList<BranchAlias>> ListAsync(CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<BranchAlias>>(Branches);
}
