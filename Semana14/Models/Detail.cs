using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Semana14.Models;

public class Detail
{
    // idDetails en el diagrama
    [Key]
    public int DetailId { get; set; }

    // Llave foránea hacia Product (Products_idProducts en el diagrama)
    public int ProductId { get; set; }

    // Llave foránea hacia Invoice (Invoices_idInvoices en el diagrama)
    public int InvoiceId { get; set; }

    public int Amount { get; set; }

    [Column(TypeName = "float")]
    public double Price { get; set; }

    [Column(TypeName = "float")]
    public double SubTotal { get; set; }

    // Propiedades de navegación
    public Product? Product { get; set; }

    public Invoice? Invoice { get; set; }
}
