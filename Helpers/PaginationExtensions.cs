using Microsoft.EntityFrameworkCore;

namespace backendCoreNet.Helpers;

public static class PaginationExtensions
{
    // Dipakai seperti: query.ToPagedResultAsync(page, pageSize)
    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
        this IQueryable<T> query, int page, int pageSize)
    {
        // Jaga nilai tetap wajar: halaman minimal 1, ukuran 1 sampai 100
        page = page < 1 ? 1 : page;
        pageSize = pageSize < 1 ? 10 : (pageSize > 100 ? 100 : pageSize);

        var total = await query.CountAsync();                 // SELECT COUNT(*)

        var items = await query
            .Skip((page - 1) * pageSize)                      // Lewati data halaman sebelumnya
            .Take(pageSize)                                   // Ambil sebanyak satu halaman
            .ToListAsync();

        return new PagedResult<T>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalItems = total,
            TotalPages = (int)Math.Ceiling(total / (double)pageSize)
        };
    }
}