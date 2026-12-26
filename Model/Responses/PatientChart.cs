namespace Model;

public sealed record PatientChart(ChartHeader Admission, MedicalRecord? Record, IEnumerable<Treatment> Treatments,
    IEnumerable<LabResult> LabResults, IEnumerable<Surgery> Surgeries);
