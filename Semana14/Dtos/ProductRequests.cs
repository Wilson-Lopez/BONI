using System.ComponentModel.DataAnnotations;

namespace Semana14.Dtos;

/// <summary>Request: Insertar Product.</summary>
public class ProductInsertRequest
{
    /// <summary>Nombre del producto.</summary>
    /// <example>Laptop</example>
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(45, ErrorMessage = "El nombre admite como máximo 45 caracteres.")]
    public string Name { get; set; } = string.Empty;

    /// <summary>Precio del producto (mayor a 0).</summary>
    /// <example>2500.50</example>
    [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0.")]
    public double Price { get; set; }
}

/// <summary>Request: Eliminar Product.</summary>
public class ProductDeleteRequest
{
    /// <summary>Id del producto a eliminar.</summary>
    /// <example>4</example>
    [Range(1, int.MaxValue, ErrorMessage = "El id debe ser mayor a 0.")]
    public int Id { get; set; }
}

/// <summary>Request: Actualizar Precio al producto.</summary>
public class ProductUpdatePriceRequest
{
    /// <summary>Id del producto.</summary>
    /// <example>1</example>
    [Range(1, int.MaxValue, ErrorMessage = "El id debe ser mayor a 0.")]
    public int Id { get; set; }

    /// <summary>Precio nuevo (mayor a 0).</summary>
    /// <example>49.90</example>
    [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0.")]
    public double Price { get; set; }

    /// <summary>
    /// Campo pedido en el enunciado. La tabla Products no tiene apellido,
    /// así que es opcional y no se guarda.
    /// </summary>
    /// <example>Torres</example>
    [StringLength(45, ErrorMessage = "LastName admite como máximo 45 caracteres.")]
    public string? LastName { get; set; }
}

/// <summary>Un producto dentro de la lista a eliminar.</summary>
public class ProductItemRequest
{
    /// <summary>Id del producto.</summary>
    /// <example>4</example>
    [Range(1, int.MaxValue, ErrorMessage = "El id debe ser mayor a 0.")]
    public int Id { get; set; }
}

/// <summary>Request: Eliminar Lista de Product.</summary>
public class ProductDeleteListRequest
{
    /// <summary>Productos a eliminar.</summary>
    [Required(ErrorMessage = "La lista de productos es obligatoria.")]
    [MinLength(1, ErrorMessage = "Envía al menos un producto.")]
    public List<ProductItemRequest> Products { get; set; } = new();
}
