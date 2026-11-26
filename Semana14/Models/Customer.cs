using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Semana14.Models;

public class Customer
{
    // idCustomers en el diagrama
    [Key]
    public int CustomerId { get; set; }

    [Required]
    [StringLength(45)]
    [Column(TypeName = "varchar(45)")]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(45)]
    [Column(TypeName = "varchar(45)")]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [StringLength(45)]
    [Column(TypeName = "varchar(45)")]
    public string DocumentNumber { get; set; } = string.Empty;

    // Columna nueva (no está en el diagrama): la pide el request
    // "Actualizar numeroDocumento al cliente". Se agregó con la migración AddEmailToCustomer.
    [StringLength(45)]
    [Column(TypeName = "varchar(45)")]
    public string? Email { get; set; }

    // Propiedad de navegación: un cliente tiene muchas facturas
    public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
}
