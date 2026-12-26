using BLL;
using DAL;

namespace API;

internal static class HospitalRegistration
{
    public static IServiceCollection AddHospital(this IServiceCollection services, string connection)
    {
        services.AddScoped(_ => new DbSession(connection));
        services.AddScoped<SystemRepository>();
        services.AddScoped<AccountRepository>();
        services.AddScoped<StaffRepository>();
        services.AddScoped<DepartmentRepository>();
        services.AddScoped<WardRepository>();
        services.AddScoped<BedRepository>();
        services.AddScoped<PatientRepository>();
        services.AddScoped<AdmissionRepository>();
        services.AddScoped<MedicalRecordRepository>();
        services.AddScoped<TreatmentRepository>();
        services.AddScoped<LabResultRepository>();
        services.AddScoped<SurgeryRepository>();
        services.AddScoped<BillingRepository>();
        services.AddScoped<ReportRepository>();

        services.AddScoped<SystemService>();
        services.AddScoped<AccountService>();
        services.AddScoped<DemoService>();
        services.AddScoped<StaffService>();
        services.AddScoped<DepartmentService>();
        services.AddScoped<WardService>();
        services.AddScoped<BedService>();
        services.AddScoped<PatientService>();
        services.AddScoped<AdmissionService>();
        services.AddScoped<AdmissionAccessService>();
        services.AddScoped<MedicalRecordService>();
        services.AddScoped<TreatmentService>();
        services.AddScoped<LabResultService>();
        services.AddScoped<SurgeryService>();
        services.AddScoped<BillingService>();
        services.AddScoped<ReportService>();
        return services;
    }
}
