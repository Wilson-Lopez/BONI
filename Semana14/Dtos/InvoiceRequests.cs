using System.ComponentModel.DataAnnotations;

namespace Semana14.Dtos;

/// <summary>Request: Insertar Invoice.</summary>
public class InvoiceInsertRequest
{
    /// <summary>Id del cliente dueño de la factura.</summary>
    /// <example>1</example>
    [Range(1, int.MaxValue, ErrorMessage = "IdCustomer debe ser mayor a 0.")]
    public int IdCustomer { get; set; }

    /// <summary>Fecha de la factura.</summary>
    /// <example>2026-11-26T10:30:00</example>
    [Required(ErrorMessage = "La fecha es obligatoria.")]
    public DateTime? Date { get; set; }

    /// <summary>Número de la factura.</summary>
    /// <example>F001-0003</example>
    [Required(ErrorMessage = "El número de factura es obligatorio.")]
    [StringLength(45, ErrorMessage = "El número de factura admite como máximo 45 caracteres.")]
    public string InvoiceNumber { get; set; } = string.Empty;

    /// <summary>Total de la factura (se recalcula al insertar detalles).</summary>
    /// <example>150.00</example>
    [Range(0, double.MaxValue, ErrorMessage = "El total no puede ser negativo.")]
    public double Total { get; set; }
}

/// <summary>Una factura dentro de la lista (el cliente va en el request principal).</summary>
public class InvoiceItemRequest
{
    /// <summary>Fecha de la factura.</summary>
    /// <example>2026-11-26T10:30:00</example>
    [Required(ErrorMessage = "La fecha es obligatoria.")]
    public DateTime? Date { get; set; }

    /// <summary>Número de la factura.</summary>
    /// <example>F001-0004</example>
    [Required(ErrorMessage = "El número de factura es obligatorio.")]
    [StringLength(45, ErrorMessage = "El número de factura admite como máximo 45 caracteres.")]
    public string InvoiceNumber { get; set; } = string.Empty;

    /// <summary>Total de la factura.</summary>
    /// <example>80.00</example>
    [Range(0, double.MaxValue, ErrorMessage = "El total no puede ser negativo.")]
    public double Total { get; set; }
}

/// <summary>Request: Insertar Lista de Factura por cliente.</summary>
public class InvoiceListInsertRequest
{
    /// <summary>Id del cliente al que se le registran todas las facturas.</summary>
    /// <example>2</example>
    [Range(1, int.MaxValue, ErrorMessage = "IdCustomer debe ser mayor a 0.")]
    public int IdCustomer { get; set; }

    /// <summary>Facturas a registrar.</summary>
    [Required(ErrorMessage = "La lista de facturas es obligatoria.")]
    [MinLength(1, ErrorMessage = "Envía al menos una factura.")]
    public List<InvoiceItemRequest> Invoices { get; set; } = new();
}

/// <summary>Un detalle (producto y cantidad) de la factura.</summary>
public class DetailItemRequest
{
    /// <summary>Id del producto.</summary>
    /// <example>1</example>
    [Range(1, int.MaxValue, ErrorMessage = "IdProduct debe ser mayor a 0.")]
    public int IdProduct { get; set; }

    /// <summary>Cantidad (mínimo 1).</summary>
    /// <example>2</example>
    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser al menos 1.")]
    public int Amount { get; set; }

    /// <summary>Precio unitario. Opcional: si no se envía, se usa el precio actual del producto.</summary>
    /// <example>45.50</example>
    [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0.")]
    public double? Price { get; set; }
}

/// <summary>Request: Insertar Factura Detalle.</summary>
public class DetailInsertRequest
{
    /// <summary>Id de la factura a la que se agregan los detalles.</summary>
    /// <example>1</example>
    [Range(1, int.MaxValue, ErrorMessage = "IdInvoice debe ser mayor a 0.")]
    public int IdInvoice { get; set; }

    /// <summary>Detalles a agregar.</summary>
    [Required(ErrorMessage = "La lista de detalles es obligatoria.")]
    [MinLength(1, ErrorMessage = "Envía al menos un detalle.")]
    public List<DetailItemRequest> Details { get; set; } = new();
}
