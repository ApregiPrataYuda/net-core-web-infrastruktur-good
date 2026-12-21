namespace backendCoreNet.Helpers;

public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();   // Data untuk halaman ini
    public int Page { get; set; }                  // Halaman saat ini
    public int PageSize { get; set; }              // Jumlah data per halaman
    public int TotalItems { get; set; }            // Total seluruh data
    public int TotalPages { get; set; }            // Total halaman
    public bool HasPrevious => Page > 1;
    public bool HasNext => Page < TotalPages;
}