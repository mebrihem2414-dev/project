namespace VoiceErp.Application.Abstractions;

public sealed record VerificationResult(bool Ok, IReadOnlyList<string> Violations);

public interface IResponseVerifier
{
    /// <summary>
    /// Every number, amount and date in the composed answer must appear in the tool result.
    /// A confident wrong financial number is the worst possible failure.
    /// </summary>
    VerificationResult Verify(string answer, string toolResultJson);
}
