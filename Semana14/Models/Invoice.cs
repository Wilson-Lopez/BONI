using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Semana14.Models;

public class Invoice
{
    // idInvoices en el diagrama
    [Key]
    public int InvoiceId { get; set; }

    // Llave foránea hacia Customer (Customers_idCustomers en el diagrama)
    public int CustomerId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime Date { get; set; }

    [Required]
    [StringLength(45)]
    [Column(TypeName = "varchar(45)")]
    public string InvoiceNumber { get; set; } = string.Empty;

    // FLOAT en el diagrama (double en C# = float en SQL Server)
    [Column(TypeName = "float")]
    public double Total { get; set; }

    // Propiedades de navegación
    public Customer? Customer { get; set; }

    public ICollection<Detail> Details { get; set; } = new List<Detail>();
}
