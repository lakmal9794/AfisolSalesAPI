using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AfisolSales.Controllers
{
    public class SalesLineController : Controller
    {
        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            //var products = await _context.Products.ToListAsync();
            return Ok();
        }

    }
}
