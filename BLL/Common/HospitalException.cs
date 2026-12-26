namespace BLL;

public sealed class HospitalException(int status, string message) : Exception(message)
{
    public int Status { get; } = status;
}
