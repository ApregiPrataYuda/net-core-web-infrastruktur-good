namespace backendCoreNet.Helpers;

// Dilempar Service saat login gagal atau akses tidak sah.
// Middleware mengubahnya jadi HTTP 401.
public class UnauthorizedException : Exception
{
    public UnauthorizedException(string message) : base(message) { }
}