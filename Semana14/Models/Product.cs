using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Semana14.Models;

public class Product
{
    // idProducts en el diagrama
    [Key]
    public int ProductId { get; set; }

    [Required]
    [StringLength(45)]
    [Column(TypeName = "varchar(45)")]
    public string Name { get; set; } = string.Empty;

    // FLOAT en el diagrama (double en C# = float en SQL Server)
    [Column(TypeName = "float")]
    public double Price { get; set; }

    // Propiedad de navegación: un producto aparece en muchos detalles
    public ICollection<Detail> Details { get; set; } = new List<Detail>();
}
