using System.ComponentModel.DataAnnotations;

namespace CinemaApi.Validation;

/// <summary>
/// Sunucu tarafı girdi doğrulaması (XSS'e karşı ilk savunma hattı):
/// metin alanlarında HTML etiketi başlatan '&lt;' ve '&gt;' karakterlerini ve
/// kontrol karakterlerini reddeder. Çıktı kodlaması (JSON encoder + React) ikinci hattır.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public sealed class SafeTextAttribute : ValidationAttribute
{
    public SafeTextAttribute()
        : base("{0} alanı HTML etiketi veya kontrol karakteri içeremez.") { }

    /// <summary>Çok satırlı alanlarda (özet gibi) satır sonuna ve sekmeye izin verir.</summary>
    public bool AllowNewLines { get; set; }

    public override bool IsValid(object? value)
    {
        if (value is null) return true;          // zorunluluğu [Required] denetler
        if (value is not string text) return false;

        foreach (var ch in text)
        {
            if (ch == '<' || ch == '>') return false;
            if (char.IsControl(ch))
            {
                var isNewLine = ch == '\n' || ch == '\r' || ch == '\t';
                if (!(AllowNewLines && isNewLine)) return false;
            }
        }
        return true;
    }
}
