using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Semana14.Data;
using Semana14.Dtos;
using Semana14.Models;

namespace Semana14.Controllers;

/// <summary>
/// Clientes: insertar, eliminar y actualizar número de documento.
/// </summary>
[Route("api/[controller]")]
[ApiController]
[Produces("application/json")]
public class CustomersController : ControllerBase
{
    private readonly FacturacionContext _context;

    public CustomersController(FacturacionContext context)
    {
        _context = context;
    }

    /// <summary>Lista todos los clientes.</summary>
    /// <response code="200">Lista de clientes.</response>
    // GET: api/Customers
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<CustomerResponse>>> GetCustomers()
    {
        return await _context.Customers
            .OrderBy(c => c.CustomerId)
            .Select(c => new CustomerResponse(
                c.CustomerId, c.FirstName, c.LastName, c.DocumentNumber, c.Email))
            .ToListAsync();
    }

    /// <summary>Obtiene un cliente por su id.</summary>
    /// <param name="id">Id del cliente.</param>
    /// <response code="200">Cliente encontrado.</response>
    /// <response code="404">El cliente no existe.</response>
    // GET: api/Customers/5
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CustomerResponse>> GetCustomer(int id)
    {
        var customer = await _context.Customers.FindAsync(id);

        if (customer == null)
        {
            return NotFound(new MessageResponse($"El cliente {id} no existe."));
        }

        return ToResponse(customer);
    }

    /// <summary>Insertar Customer.</summary>
    /// <param name="request">Nombres, apellidos y número de documento.</param>
    /// <response code="201">Cliente creado.</response>
    /// <response code="400">Datos inválidos.</response>
    // POST: api/Customers
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CustomerResponse>> InsertCustomer(CustomerInsertRequest request)
    {
        var customer = new Customer
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            DocumentNumber = request.DocumentNumber.Trim()
        };

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetCustomer), new { id = customer.CustomerId }, ToResponse(customer));
    }

    /// <summary>Actualizar numeroDocumento al cliente.</summary>
    /// <remarks>También actualiza el email si se envía.</remarks>
    /// <param name="request">Id del cliente, número de documento nuevo y email.</param>
    /// <response code="200">Cliente actualizado.</response>
    /// <response code="400">Datos inválidos.</response>
    /// <response code="404">El cliente no existe.</response>
    // PUT: api/Customers/document-number
    [HttpPut("document-number")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CustomerResponse>> UpdateDocumentNumber(CustomerUpdateDocumentRequest request)
    {
        var customer = await _context.Customers.FindAsync(request.Id);

        if (customer == null)
        {
            return NotFound(new MessageResponse($"El cliente {request.Id} no existe."));
        }

        customer.DocumentNumber = request.DocumentNumber.Trim();

        if (!string.IsNullOrWhiteSpace(request.Email))
        {
            customer.Email = request.Email.Trim();
        }

        await _context.SaveChangesAsync();

        return ToResponse(customer);
    }

    /// <summary>Eliminar Customer.</summary>
    /// <remarks>No se puede eliminar un cliente que tiene facturas.</remarks>
    /// <param name="request">Id del cliente.</param>
    /// <response code="200">Cliente eliminado.</response>
    /// <response code="404">El cliente no existe.</response>
    /// <response code="409">El cliente tiene facturas registradas.</response>
    // DELETE: api/Customers
    [HttpDelete]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<MessageResponse>> DeleteCustomer(CustomerDeleteRequest request)
    {
        var customer = await _context.Customers.FindAsync(request.Id);

        if (customer == null)
        {
            return NotFound(new MessageResponse($"El cliente {request.Id} no existe."));
        }

        var invoiceCount = await _context.Invoices.CountAsync(i => i.CustomerId == request.Id);
        if (invoiceCount > 0)
        {
            return Conflict(new MessageResponse(
                $"No se puede eliminar el cliente {request.Id}: tiene {invoiceCount} factura(s)."));
        }

        _context.Customers.Remove(customer);
        await _context.SaveChangesAsync();

        return new MessageResponse(
            $"Cliente {request.Id} ({customer.FirstName} {customer.LastName}) eliminado.");
    }

    private static CustomerResponse ToResponse(Customer c) =>
        new(c.CustomerId, c.FirstName, c.LastName, c.DocumentNumber, c.Email);
}
