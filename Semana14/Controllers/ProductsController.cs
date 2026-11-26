using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Semana14.Data;
using Semana14.Dtos;
using Semana14.Models;

namespace Semana14.Controllers;

/// <summary>
/// Productos: insertar, actualizar precio, eliminar uno y eliminar una lista.
/// </summary>
[Route("api/[controller]")]
[ApiController]
[Produces("application/json")]
public class ProductsController : ControllerBase
{
    private readonly FacturacionContext _context;

    public ProductsController(FacturacionContext context)
    {
        _context = context;
    }

    /// <summary>Lista todos los productos.</summary>
    /// <response code="200">Lista de productos.</response>
    // GET: api/Products
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ProductResponse>>> GetProducts()
    {
        return await _context.Products
            .OrderBy(p => p.ProductId)
            .Select(p => new ProductResponse(p.ProductId, p.Name, p.Price))
            .ToListAsync();
    }

    /// <summary>Obtiene un producto por su id.</summary>
    /// <param name="id">Id del producto.</param>
    /// <response code="200">Producto encontrado.</response>
    /// <response code="404">El producto no existe.</response>
    // GET: api/Products/5
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductResponse>> GetProduct(int id)
    {
        var product = await _context.Products.FindAsync(id);

        if (product == null)
        {
            return NotFound(new MessageResponse($"El producto {id} no existe."));
        }

        return ToResponse(product);
    }

    /// <summary>Insertar Product.</summary>
    /// <param name="request">Nombre y precio del producto.</param>
    /// <response code="201">Producto creado.</response>
    /// <response code="400">Datos inválidos.</response>
    // POST: api/Products
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ProductResponse>> InsertProduct(ProductInsertRequest request)
    {
        var product = new Product
        {
            Name = request.Name.Trim(),
            Price = request.Price
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetProduct), new { id = product.ProductId }, ToResponse(product));
    }

    /// <summary>Actualizar Precio al producto.</summary>
    /// <param name="request">Id del producto y precio nuevo.</param>
    /// <response code="200">Precio actualizado; devuelve el producto.</response>
    /// <response code="400">Datos inválidos.</response>
    /// <response code="404">El producto no existe.</response>
    // PUT: api/Products/price
    [HttpPut("price")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductResponse>> UpdatePrice(ProductUpdatePriceRequest request)
    {
        var product = await _context.Products.FindAsync(request.Id);

        if (product == null)
        {
            return NotFound(new MessageResponse($"El producto {request.Id} no existe."));
        }

        // Solo cambia el precio (LastName no existe en la tabla Products)
        product.Price = request.Price;
        await _context.SaveChangesAsync();

        return ToResponse(product);
    }

    /// <summary>Eliminar Product.</summary>
    /// <remarks>No se puede eliminar un producto que ya está en el detalle de alguna factura.</remarks>
    /// <param name="request">Id del producto.</param>
    /// <response code="200">Producto eliminado.</response>
    /// <response code="404">El producto no existe.</response>
    /// <response code="409">El producto está usado en detalles de factura.</response>
    // DELETE: api/Products
    [HttpDelete]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<MessageResponse>> DeleteProduct(ProductDeleteRequest request)
    {
        var product = await _context.Products.FindAsync(request.Id);

        if (product == null)
        {
            return NotFound(new MessageResponse($"El producto {request.Id} no existe."));
        }

        if (await _context.Details.AnyAsync(d => d.ProductId == request.Id))
        {
            return Conflict(new MessageResponse(
                $"No se puede eliminar el producto {request.Id}: está en el detalle de una o más facturas."));
        }

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        return new MessageResponse($"Producto {request.Id} ({product.Name}) eliminado.");
    }

    /// <summary>Eliminar Lista de Product.</summary>
    /// <remarks>
    /// Se eliminan todos o ninguno: si algún id no existe o está usado en una factura,
    /// no se borra nada y se indica cuáles fallaron.
    /// </remarks>
    /// <param name="request">Lista de productos (solo se necesita el id).</param>
    /// <response code="200">Productos eliminados.</response>
    /// <response code="400">Lista vacía o datos inválidos.</response>
    /// <response code="404">Algún producto no existe.</response>
    /// <response code="409">Algún producto está usado en detalles de factura.</response>
    // DELETE: api/Products/list
    [HttpDelete("list")]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(MessageResponse), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<MessageResponse>> DeleteProductList(ProductDeleteListRequest request)
    {
        var ids = request.Products.Select(p => p.Id).Distinct().ToList();

        var products = await _context.Products
            .Where(p => ids.Contains(p.ProductId))
            .ToListAsync();

        var missing = ids.Except(products.Select(p => p.ProductId)).ToList();
        if (missing.Count > 0)
        {
            return NotFound(new MessageResponse(
                $"No existen los productos: {string.Join(", ", missing)}. No se eliminó ninguno."));
        }

        var inUse = await _context.Details
            .Where(d => ids.Contains(d.ProductId))
            .Select(d => d.ProductId)
            .Distinct()
            .ToListAsync();
        if (inUse.Count > 0)
        {
            return Conflict(new MessageResponse(
                $"Están en facturas y no se pueden eliminar: {string.Join(", ", inUse)}. No se eliminó ninguno."));
        }

        _context.Products.RemoveRange(products);
        await _context.SaveChangesAsync();

        return new MessageResponse(
            $"{products.Count} producto(s) eliminado(s): {string.Join(", ", ids)}.");
    }

    private static ProductResponse ToResponse(Product p) => new(p.ProductId, p.Name, p.Price);
}
