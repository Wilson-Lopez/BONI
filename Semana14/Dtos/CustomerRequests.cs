using System.ComponentModel.DataAnnotations;

namespace Semana14.Dtos;

/// <summary>Request: Insertar Customer.</summary>
public class CustomerInsertRequest
{
    /// <summary>Nombres del cliente.</summary>
    /// <example>Carlos</example>
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(45, ErrorMessage = "El nombre admite como máximo 45 caracteres.")]
    public string FirstName { get; set; } = string.Empty;

    /// <summary>Apellidos del cliente.</summary>
    /// <example>Mendoza</example>
    [Required(ErrorMessage = "El apellido es obligatorio.")]
    [StringLength(45, ErrorMessage = "El apellido admite como máximo 45 caracteres.")]
    public string LastName { get; set; } = string.Empty;

    /// <summary>Número de documento (DNI, RUC, etc.).</summary>
    /// <example>70123456</example>
    [Required(ErrorMessage = "El número de documento es obligatorio.")]
    [StringLength(45, ErrorMessage = "El número de documento admite como máximo 45 caracteres.")]
    public string DocumentNumber { get; set; } = string.Empty;
}

/// <summary>Request: Eliminar Customer.</summary>
public class CustomerDeleteRequest
{
    /// <summary>Id del cliente a eliminar.</summary>
    /// <example>3</example>
    [Range(1, int.MaxValue, ErrorMessage = "El id debe ser mayor a 0.")]
    public int Id { get; set; }
}

/// <summary>Request: Actualizar numeroDocumento al cliente.</summary>
public class CustomerUpdateDocumentRequest
{
    /// <summary>Id del cliente.</summary>
    /// <example>1</example>
    [Range(1, int.MaxValue, ErrorMessage = "El id debe ser mayor a 0.")]
    public int Id { get; set; }

    /// <summary>Número de documento nuevo.</summary>
    /// <example>20123456789</example>
    [Required(ErrorMessage = "El número de documento es obligatorio.")]
    [StringLength(45, ErrorMessage = "El número de documento admite como máximo 45 caracteres.")]
    public string DocumentNumber { get; set; } = string.Empty;

    /// <summary>Email del cliente. Opcional: si no se envía, se mantiene el actual.</summary>
    /// <example>ana.torres@empresa.com</example>
    [EmailAddress(ErrorMessage = "El email no tiene un formato válido.")]
    [StringLength(45, ErrorMessage = "El email admite como máximo 45 caracteres.")]
    public string? Email { get; set; }
}
