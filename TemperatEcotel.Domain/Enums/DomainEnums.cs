namespace TemperatEcotel.Domain.Enums
{
    public enum BookingStatus
    {
        Pending,
        Confirmed,
        Cancelled,
        CheckedIn,
        CheckedOut
    }

    public enum PaymentStatus
    {
        Pending,
        Success,
        Failed,
        Refunded
    }

    public enum RoomStatus
    {
        Active,
        Maintenance,
        Blocked
    }

    public enum BedType
    {
        King,
        Queen,
        Double,
        Twin
    }

    public enum PaymentMethod
    {
        Stripe,
        Khalti,
        Esewa,
        BankTransfer,
        Cash,
        Points
    }

    public enum UserRole
    {
        Admin,
        Staff,
        Guest
    }
}
