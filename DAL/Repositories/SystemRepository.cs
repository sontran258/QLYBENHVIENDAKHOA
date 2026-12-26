namespace DAL;

public sealed class SystemRepository(DbSession db)
{
    public Task<int> LayPhienBanCoSoDuLieu() => db.One<int>("SELECT VersionNumber FROM dbo.HospitalSchema");
}
