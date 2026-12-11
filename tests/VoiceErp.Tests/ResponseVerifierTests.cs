using VoiceErp.Infrastructure.Verification;

namespace VoiceErp.Tests;

public class ResponseVerifierTests
{
    private const string Result = """{"branchName":"فرع العريش","total":18450,"invoiceCount":7,"currency":"EGP"}""";

    [Fact]
    public void Accepts_an_answer_that_only_uses_numbers_from_the_result()
    {
        var verifier = new ResponseVerifier();
        var check = verifier.Verify("مبيعات فرع العريش النهاردة 18450 EGP من 7 فواتير.", Result);
        Assert.True(check.Ok);
    }

    [Fact]
    public void Catches_a_number_that_is_not_in_the_result()
    {
        var verifier = new ResponseVerifier();
        var check = verifier.Verify("مبيعات فرع العريش النهاردة 20000 EGP.", Result);
        Assert.False(check.Ok);
        Assert.Contains("20000", check.Violations);
    }
}
