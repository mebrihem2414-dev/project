namespace VoiceErp.Application.Models;

/// <summary>Server to client events. Mirrors the SignalR and SSE contract in docs/08.</summary>
public abstract record AssistantEvent(string Type);

public sealed record TranscriptFinal(string Text) : AssistantEvent("TranscriptFinal");
public sealed record ToolStarted(string Name) : AssistantEvent("ToolStarted");
public sealed record ToolFinished(string Name, string Summary) : AssistantEvent("ToolFinished");
public sealed record ClarifyingQuestion(string Question) : AssistantEvent("ClarifyingQuestion");
public sealed record TextDelta(string Text) : AssistantEvent("TextDelta");
public sealed record AnswerCompleted(Guid TurnId, bool Verified, string Provenance) : AssistantEvent("AnswerCompleted");
public sealed record ErrorEvent(string Code, string Message) : AssistantEvent("Error");
