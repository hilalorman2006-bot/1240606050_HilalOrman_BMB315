namespace CinemaApi.Models;

public static class Roles
{
    public const string Admin = "Admin";
    public const string User = "User";
}

public enum TicketType
{
    Full,
    Student
}

// Salon yerleşimi: 10 sıra (A-J) x 10 koltuk = 100 kişilik
public static class HallLayout
{
    public const string Rows = "ABCDEFGHIJ";
    public const int SeatsPerRow = 10;
    public const int Capacity = 100;
    public const int MaxSeatsPerReservation = 8;
}
