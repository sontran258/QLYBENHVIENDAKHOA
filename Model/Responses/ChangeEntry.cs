namespace Model;

public sealed record ChangeEntry(long Id, string Entity, int EntityId, string ActionName, int ActorId, DateTime ChangedAt, string BeforeJson);
