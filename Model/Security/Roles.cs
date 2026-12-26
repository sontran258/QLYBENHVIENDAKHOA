namespace Model;

public static class Roles
{
    public const string Admin = "Admin", Doctor = "Doctor", Accountant = "Accountant", Patient = "Patient",
        Nursing = "Nurse,Caregiver", Clinical = "Doctor,Nurse,Caregiver,Patient",
        Reception = "Admin,Doctor,Nurse,Caregiver", Finance = "Admin,Accountant";
}
