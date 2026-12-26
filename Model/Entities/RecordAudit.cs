namespace Model;

public sealed record RecordAudit(int Revision, int ActorId, DateTime ChangedAt, string Reason, string? BeforeJson, string AfterJson);
