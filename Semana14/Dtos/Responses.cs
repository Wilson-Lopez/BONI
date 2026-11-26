namespace Semana14.Dtos;

public record ProductResponse(int ProductId, string Name, double Price);

public record CustomerResponse(
    int CustomerId,
    string FirstName,
    string LastName,
    string DocumentNumber,
    string? Email);

public record DetailResponse(
    int DetailId,
    int ProductId,
    string ProductName,
    int Amount,
    double Price,
    double SubTotal);

// Factura con el nombre del cliente y sus detalles
public record InvoiceResponse(
    int InvoiceId,
    int CustomerId,
    string CustomerName,
    DateTime Date,
    string InvoiceNumber,
    double Total,
    List<DetailResponse> Details);

// Mensaje simple para confirmaciones y errores
public record MessageResponse(string Message);
