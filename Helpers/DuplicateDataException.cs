namespace backendCoreNet.Helpers;

// Dilempar Service saat data sudah ada (kode role atau email kembar).
// Nanti middleware mengubahnya jadi HTTP 409.
public class DuplicateDataException : Exception
{
    public DuplicateDataException(string message) : base(message) { }
}