namespace DAL;

public sealed class SurgeryRepository(DbSession db)
{
    public Task<IEnumerable<Surgery>> TraCuuLich(Account user, DateTime from, DateTime to, string? q) => db.Rows<Surgery>("""
        SELECT s.Id,s.AdmissionId,s.DoctorId,s.Kind,s.Name,s.Room,s.StartsAt,s.EndsAt,s.Status,s.Cost,s.Covered,s.UpdatedBy,s.UpdatedAt FROM dbo.Surgeries s JOIN dbo.Admissions a ON a.Id=s.AdmissionId
        JOIN dbo.Beds b ON b.Id=a.BedId JOIN dbo.Wards w ON w.Id=b.WardId
        WHERE (@q IS NULL OR CHARINDEX(@q,CONCAT_WS(N' ', s.Id,s.Name,s.Kind,s.Room,s.Status) COLLATE Latin1_General_100_CI_AI)>0) AND s.StartsAt<@to AND s.EndsAt>@from AND (a.DoctorId=@Id OR a.PatientId=@PatientId
        OR (@Role IN ('Nurse','Caregiver') AND w.DepartmentId=@DepartmentId AND a.DischargedAt IS NULL))
        ORDER BY s.StartsAt
        """, new { user.Id, user.PatientId, user.Role, user.DepartmentId, from, to, q });

    public Task<int> DatLich(int id, ScheduleSurgeryRequest r, int actor) => db.One<int>("""
        INSERT dbo.Surgeries(AdmissionId,DoctorId,Kind,Name,Room,StartsAt,EndsAt,Cost,Covered,UpdatedBy)
        OUTPUT inserted.Id
        SELECT @Id,@Actor,@Kind,@Name,@Room,@StartsAt,@EndsAt,@Cost,@Covered,@Actor
        WHERE NOT EXISTS (
          SELECT 1 FROM dbo.Surgeries WITH (UPDLOCK,HOLDLOCK)
          WHERE StartsAt<@EndsAt AND ((Status='Scheduled' AND EndsAt>@StartsAt)
                OR (Status='Completed' AND UpdatedAt>@StartsAt))
          AND (DoctorId=@Actor OR AdmissionId=@Id OR Room=@Room));
        """, new
    {
        id,
        actor,
        r.Kind,
        r.Name,
        Room = r.Room.Trim(),
        StartsAt = r.StartsAt.UtcDateTime,
        EndsAt = r.EndsAt.UtcDateTime,
        r.Cost,
        r.Covered
    });

    public Task<int> CapNhatTrangThaiLich(int id, int surgeryId, string status, int actor) => db.Run("""
        UPDATE dbo.Surgeries SET Status=@status,UpdatedBy=@actor,UpdatedAt=SYSUTCDATETIME()
        WHERE AdmissionId=@id AND Id=@surgeryId AND Status='Scheduled'
        AND (@status='Cancelled' OR StartsAt<=SYSUTCDATETIME())
        """, new { id, surgeryId, status, actor });

    public Task<int> LuuLichTruocThayDoi(int id, int itemId, int actor, string action) => db.Run("""
        INSERT dbo.ChangeHistory(AdmissionId,Entity,EntityId,ActionName,ActorId,BeforeJson)
        SELECT t.AdmissionId,'Surgery',t.Id,@action,@actor,
            (SELECT h.* FROM dbo.Surgeries h WHERE h.Id=t.Id FOR JSON PATH,INCLUDE_NULL_VALUES,WITHOUT_ARRAY_WRAPPER)
        FROM dbo.Surgeries t WITH (UPDLOCK,HOLDLOCK)
        WHERE t.Id=@itemId AND t.AdmissionId=@id
        """, new { id, itemId, actor, action });

    public Task<int> CapNhatLich(int id, int itemId, ScheduleSurgeryRequest r, int actor) => db.Run("""
        UPDATE dbo.Surgeries SET Kind=@Kind,Name=@Name,Room=@Room,StartsAt=@StartsAt,EndsAt=@EndsAt,
            Cost=@Cost,Covered=@Covered,UpdatedBy=@actor,UpdatedAt=SYSUTCDATETIME()
        WHERE AdmissionId=@id AND Id=@itemId AND Status='Scheduled'
        AND NOT EXISTS (SELECT 1 FROM dbo.Surgeries WITH (UPDLOCK,HOLDLOCK)
            WHERE Id<>@itemId AND StartsAt<@EndsAt AND ((Status='Scheduled' AND EndsAt>@StartsAt)
                OR (Status='Completed' AND UpdatedAt>@StartsAt))
            AND (DoctorId=@actor OR AdmissionId=@id OR Room=@Room))
        """, new
    {
        id,
        itemId,
        r.Kind,
        r.Name,
        Room = r.Room.Trim(),
        StartsAt = r.StartsAt.UtcDateTime,
        EndsAt = r.EndsAt.UtcDateTime,
        r.Cost,
        r.Covered,
        actor
    });
}
