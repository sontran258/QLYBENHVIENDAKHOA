using System.ComponentModel.DataAnnotations;

namespace Model;

public sealed record AdmitPatientRequest([Range(1, int.MaxValue)] int PatientId, [Range(1, int.MaxValue)] int DoctorId,
    [Range(1, int.MaxValue)] int BedId);
