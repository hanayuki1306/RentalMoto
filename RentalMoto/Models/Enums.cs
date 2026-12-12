namespace RentalMoto.Models;

public enum Role
{
    CUSTOMER,
    STAFF,
    MANAGER
}

public enum VehicleStatus
{
    AVAILABLE,
    RENTED,
    MAINTENANCE,
    INACTIVE
}

public enum RequestStatus
{
    PENDING,
    CONFIRMED,
    REJECTED,
    CANCELLED
}

public enum ContractStatus
{
    ACTIVE,
    PENDING_PAYMENT,
    COMPLETED,
    DISPUTED
}

public enum PaymentType
{
    DEPOSIT,
    FINAL,
    REFUND,
    DAMAGE
}

public enum RentalType
{
    DAILY,
    HOURLY
}
