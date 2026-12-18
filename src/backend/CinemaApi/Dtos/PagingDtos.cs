using System.ComponentModel.DataAnnotations;

namespace CinemaApi.Dtos;

/// <summary>Sayfalama parametreleri: ?page=1&pageSize=10</summary>
public class PageQuery
{
    [Range(1, 100000)]
    public int Page { get; set; } = 1;

    [Range(1, 50)]
    public int PageSize { get; set; } = 10;
}

/// <summary>Film listesi: arama, tür filtresi, sıralama ve sayfalama.</summary>
public class MovieListQuery : PageQuery
{
    [StringLength(100)]
    public string? Search { get; set; }

    [StringLength(50)]
    public string? Genre { get; set; }

    [AllowedValues("title", "duration", "newest", ErrorMessage = "Sort şunlardan biri olmalı: title, duration, newest.")]
    public string Sort { get; set; } = "title";

    [AllowedValues("asc", "desc", ErrorMessage = "Order asc veya desc olmalı.")]
    public string Order { get; set; } = "asc";
}

/// <summary>Sayfalı liste yanıtı: kayıtlar + sayfa bilgileri.</summary>
public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
    public bool HasPrevious { get; set; }
    public bool HasNext { get; set; }

    public static PagedResult<T> Create(List<T> items, int page, int pageSize, int totalCount)
    {
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        return new PagedResult<T>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = totalPages,
            HasPrevious = page > 1,
            HasNext = page < totalPages
        };
    }
}
