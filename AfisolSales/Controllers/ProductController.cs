using AfisolSales.Data;
using AfisolSales.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProductController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetProducts()
    {
        var products = await _context.tblProducts.ToListAsync();
        if (products.Count == 0) return Ok(new { message = "No products found" });
        return Ok(products);
    }

    [HttpPost]
    public async Task<IActionResult> AddProduct([FromBody] Product product)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        _context.tblProducts.Add(product);
        await _context.SaveChangesAsync();
        return Ok(new { message = "Product added", id = product.ProductID });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProduct(int id, [FromBody] Product product)
    {
        var existing = await _context.tblProducts.FindAsync(id);
        if (existing == null) return NotFound();

        existing.ProductName = product.ProductName;
        existing.Quantity = product.Quantity;
        existing.UnitPrice = product.UnitPrice;

        await _context.SaveChangesAsync();
        return Ok(new { message = "Product updated" });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var existing = await _context.tblProducts.FindAsync(id);
        if (existing == null) return NotFound();

        _context.tblProducts.Remove(existing);
        await _context.SaveChangesAsync();
        return Ok(new { message = "Product deleted" });
    }
}
