namespace CinemaApi.Services;

public static class SearchEscaper
{
    /// <summary>
    /// ILIKE desenlerinde özel anlam taşıyan \ % _ karakterlerini kaçırır.
    /// Böylece kullanıcı "%" yazarak tüm kayıtları döndüremez; arama yalnızca düz metin olarak çalışır.
    /// (Değerin kendisi zaten parametre olarak gönderilir, SQL metnine eklenmez.)
    /// </summary>
    public static string EscapeLike(string input) =>
        input.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
}
