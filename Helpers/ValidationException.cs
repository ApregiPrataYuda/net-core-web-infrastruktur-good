namespace backendCoreNet.Helpers;

// Dilempar Service saat data yang masuk tidak valid atau tidak ditemukan.
// Nanti middleware mengubahnya jadi HTTP 400.
public class ValidationException : Exception
{
    public ValidationException(string message) : base(message) { }
}