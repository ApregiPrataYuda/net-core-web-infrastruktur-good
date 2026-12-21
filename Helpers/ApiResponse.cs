namespace backendCoreNet.Helpers;

// Pembungkus standar untuk SEMUA respons API
// T = tipe data yang dikirim (Role, User, daftar, dll)
public class ApiResponse<T>
{
    public bool Success { get; set; }        // true = berhasil, false = gagal
    public string Message { get; set; } = "";// Pesan untuk manusia
    public T? Data { get; set; }             // Isi data (null kalau gagal)

    // Cara cepat membuat respons sukses
    public static ApiResponse<T> Ok(T data, string message = "Berhasil")
        => new() { Success = true, Message = message, Data = data };

    // Cara cepat membuat respons gagal
    public static ApiResponse<T> Fail(string message)
        => new() { Success = false, Message = message, Data = default };
}