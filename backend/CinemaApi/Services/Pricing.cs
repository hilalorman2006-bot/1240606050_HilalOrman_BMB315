using CinemaApi.Models;

namespace CinemaApi.Services;

// Fiyat kuralları (ön yüzdeki kurallarla aynı)
public static class Pricing
{
    public const decimal ServiceFee = 15m;
    public const decimal FullPrice = 390m;
    public const decimal StudentPrice = 360m;
    public const decimal PublicDayPrice = 250m;   // Çarşamba halk günü

    public static bool IsPublicDay(DateOnly date) => date.DayOfWeek == DayOfWeek.Wednesday;

    public static decimal TicketPrice(DateOnly date, TicketType type) =>
        IsPublicDay(date) ? PublicDayPrice : type == TicketType.Student ? StudentPrice : FullPrice;
}
