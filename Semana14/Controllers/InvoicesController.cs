using System.Linq.Expressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Semana14.Data;
using Semana14.Dtos;
using Semana14.Models;

namespace Semana14.Controllers;

/// <summary>
/// Facturas: insertar una, insertar una lista por cliente e insertar detalles.
/// </summary>
[Route("api/[controller]")]
[ApiController]
[Produces("application/json")]
public class InvoicesController : ControllerBase
{
    private readonly FacturacionContext _context;

    public InvoicesController(FacturacionContext context)
    {
        _context = context;
    }

    /// <summary>Lista las facturas con su cliente y sus detalles.</summary>
    /// <param name="idCustomer">Filtra por cliente. Opcional.</param>
    /// <response code="200">Lista de facturas.</response>
    // GET: api/Invoices?idCustomer=1
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<InvoiceResponse>>> GetInvoices(int? idCustomer)
    {
        var query = _context.Invoices.AsQueryable();

        if (idCustomer.HasValue)
        {
            query = query.Where(i => i.CustomerId == idCustomer.Value);
        }

        return await query
            .OrderBy(i => i.InvoiceId)
            .Select(ToResponse)
            .ToListAsync();
    }

    /// <summary>Obtiene una factura por su id, con su cliente y sus detalles.</summary>
    /// <param name="id">Id de la factura.</param>
    /// <response code="200">Factura encontrada.</response>
    /// <response code="404">La factura no existe.</response>
    // GET: api/Invoices/5
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<InvoiceResponse>> GetInvoice(int id)
    {
        var invoice = await _context.Invoices
            .Where(i => i.InvoiceId == id)
            .Select(ToResponse)
            .FirstOrDefaultAsync();

        if (invoice == null)
        {
            return NotFound(new MessageResponse($"La factura {id} no existe."));
        }

        return invoice;
    }

    /// <summary>Insertar Invoice.</summary>
    /// <param name="request">Cliente, fecha, número de factura y total.</param>
    /// <response code="201">Factura creada.</response>
    /// <response code="400">Datos inválidos.</response>
    /// <response code="404">El cliente no existe.</response>
    // POST: api/Invoices
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<InvoiceResponse>> InsertInvoice(InvoiceInsertRequest request)
    {
        if (!await _context.Customers.AnyAsync(c => c.CustomerId == request.IdCustomer))
        {
            return NotFound(new MessageResponse($"El cliente {request.IdCustomer} no existe."));
        }

        var invoice = new Invoice
        {
            CustomerId = request.IdCustomer,
            Date = request.Date!.Value,
            InvoiceNumber = request.InvoiceNumber.Trim(),
            Total = request.Total
        };

        _context.Invoices.Add(invoice);
        await _context.SaveChangesAsync();

        var created = await FindResponse(invoice.InvoiceId);
        return CreatedAtAction(nameof(GetInvoice), new { id = invoice.InvoiceId }, created);
    }

    /// <summary>Insertar Lista de Factura por cliente.</summary>
    /// <remarks>Todas las facturas de la lista se registran para el mismo cliente (idCustomer).</remarks>
    /// <param name="request">Id del cliente y lista de facturas.</param>
    /// <response code="201">Facturas creadas.</response>
    /// <response code="400">Lista vacía o datos inválidos.</response>
    /// <response code="404">El cliente no existe.</response>
    // POST: api/Invoices/list
    [HttpPost("list")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<InvoiceResponse>>> InsertInvoiceList(InvoiceListInsertRequest request)
    {
        if (!await _context.Customers.AnyAsync(c => c.CustomerId == request.IdCustomer))
        {
            return NotFound(new MessageResponse($"El cliente {request.IdCustomer} no existe."));
        }

        var invoices = request.Invoices
            .Select(item => new Invoice
            {
                CustomerId = request.IdCustomer,
                Date = item.Date!.Value,
                InvoiceNumber = item.InvoiceNumber.Trim(),
                Total = item.Total
            })
            .ToList();

        // Un solo SaveChanges: se guardan todas o ninguna
        _context.Invoices.AddRange(invoices);
        await _context.SaveChangesAsync();

        var ids = invoices.Select(i => i.InvoiceId).ToList();
        var created = await _context.Invoices
            .Where(i => ids.Contains(i.InvoiceId))
            .OrderBy(i => i.InvoiceId)
            .Select(ToResponse)
            .ToListAsync();

        return CreatedAtAction(nameof(GetInvoices), new { idCustomer = request.IdCustomer }, created);
    }

    /// <summary>Insertar Factura Detalle.</summary>
    /// <remarks>
    /// Agrega productos a una factura existente. Por cada detalle:
    /// si no se envía <c>price</c> se usa el precio actual del producto, y
    /// <c>subTotal = amount × price</c>. Al final el <c>total</c> de la factura
    /// se recalcula como la suma de todos sus subtotales.
    /// </remarks>
    /// <param name="request">Id de la factura y lista de detalles.</param>
    /// <response code="201">Detalles agregados; devuelve la factura completa.</response>
    /// <response code="400">Lista vacía o datos inválidos.</response>
    /// <response code="404">La factura o algún producto no existe.</response>
    // POST: api/Invoices/details
    [HttpPost("details")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<InvoiceResponse>> InsertDetails(DetailInsertRequest request)
    {
        var invoice = await _context.Invoices.FindAsync(request.IdInvoice);

        if (invoice == null)
        {
            return NotFound(new MessageResponse($"La factura {request.IdInvoice} no existe."));
        }

        var productIds = request.Details.Select(d => d.IdProduct).Distinct().ToList();
        var products = await _context.Products
            .Where(p => productIds.Contains(p.ProductId))
            .ToDictionaryAsync(p => p.ProductId);

        var missing = productIds.Where(id => !products.ContainsKey(id)).ToList();
        if (missing.Count > 0)
        {
            return NotFound(new MessageResponse(
                $"No existen los productos: {string.Join(", ", missing)}. No se agregó ningún detalle."));
        }

        var newDetails = request.Details
            .Select(item =>
            {
                var price = item.Price ?? products[item.IdProduct].Price;
                return new Detail
                {
                    InvoiceId = invoice.InvoiceId,
                    ProductId = item.IdProduct,
                    Amount = item.Amount,
                    Price = price,
                    SubTotal = Math.Round(item.Amount * price, 2)
                };
            })
            .ToList();

        // Total = subtotales que ya tenía la factura + subtotales nuevos
        var previousTotal = await _context.Details
            .Where(d => d.InvoiceId == invoice.InvoiceId)
            .SumAsync(d => d.SubTotal);
        invoice.Total = Math.Round(previousTotal + newDetails.Sum(d => d.SubTotal), 2);

        // Un solo SaveChanges: detalles y total se guardan juntos
        _context.Details.AddRange(newDetails);
        await _context.SaveChangesAsync();

        var updated = await FindResponse(invoice.InvoiceId);
        return CreatedAtAction(nameof(GetInvoice), new { id = invoice.InvoiceId }, updated);
    }

    private Task<InvoiceResponse?> FindResponse(int id) =>
        _context.Invoices
            .Where(i => i.InvoiceId == id)
            .Select(ToResponse)
            .FirstOrDefaultAsync();

    // Proyección de Invoice a InvoiceResponse (EF la traduce a un solo SELECT)
    private static readonly Expression<Func<Invoice, InvoiceResponse>> ToResponse = i =>
        new InvoiceResponse(
            i.InvoiceId,
            i.CustomerId,
            i.Customer!.FirstName + " " + i.Customer.LastName,
            i.Date,
            i.InvoiceNumber,
            i.Total,
            i.Details
                .OrderBy(d => d.DetailId)
                .Select(d => new DetailResponse(
                    d.DetailId, d.ProductId, d.Product!.Name, d.Amount, d.Price, d.SubTotal))
                .ToList());
}
