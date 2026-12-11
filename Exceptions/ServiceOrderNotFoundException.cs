namespace VehicleServiceManagement.Api.Exceptions;

/// <summary>
/// Custom domain exception thrown when a requested vehicle service order ID does not exist.
/// </summary>
public class ServiceOrderNotFoundException : Exception
{
    public ServiceOrderNotFoundException(int orderId)
        : base($"Vehicle service order with ID {orderId} was not found.")
    {
    }
}
