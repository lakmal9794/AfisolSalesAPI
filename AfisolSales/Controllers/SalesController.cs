using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AfisolSales.Data;
using AfisolSales.Models;
using AfisolSales.Dtos;
using AutoMapper;

namespace AfisolSales.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public SalesController(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // GET: api/sales
        [HttpGet]
        public async Task<IActionResult> GetAllSales()
        {
            var sales = await _context.tblSales
                .Include(s => s.SalesLines)
                    .ThenInclude(sl => sl.Product) // Include Product for names
                .ToListAsync();

            var salesDto = sales.Select(s => new SalesDto
            {
                SalesID = s.SalesID,
                InvNo = s.InvNo,
                SalesDate = s.SalesDate,
                Amount = s.SalesLines.Sum(sl => sl.Total),
                CustomerName = s.CustomerName,
                Address = s.Address,
                TelephoneNumber = s.TelephoneNumber,
                SalesType = s.SalesType,
                SalesLines = s.SalesLines.Select(sl => new SalesLineDto
                {
                    SalesLineID = sl.SalesLineID,
                    ProductName = sl.Product?.ProductName ?? "Unknown",
                    Quantity = sl.Quantity,
                    UnitPrice = sl.UnitPrice,
                    Total = sl.Total
                }).ToList()
            }).ToList();

            return Ok(salesDto);
        }

        // GET: api/sales/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSale(int id)
        {
            var sale = await _context.tblSales
                .Include(s => s.SalesLines)
                    .ThenInclude(sl => sl.Product)
                .FirstOrDefaultAsync(s => s.SalesID == id);

            if (sale == null)
                return NotFound();

            var saleDto = new SalesDto
            {
                SalesID = sale.SalesID,
                InvNo = sale.InvNo,
                SalesDate = sale.SalesDate,
                Amount = sale.SalesLines.Sum(sl => sl.Total),
                CustomerName = sale.CustomerName,
                Address = sale.Address,
                TelephoneNumber = sale.TelephoneNumber,
                SalesType = sale.SalesType,
                SalesLines = sale.SalesLines.Select(sl => new SalesLineDto
                {
                    SalesLineID = sl.SalesLineID,
                    ProductName = sl.Product?.ProductName ?? "Unknown",
                    Quantity = sl.Quantity,
                    UnitPrice = sl.UnitPrice,
                    Total = sl.Total
                }).ToList()
            };

            return Ok(saleDto);
        }

        // POST: api/sales
        [HttpPost]
        public async Task<IActionResult> CreateSale(CreateSalesDto dto)
        {
            if (dto.SalesLines == null || dto.SalesLines.Count == 0)
                return BadRequest("Add at least one product.");

            var sale = new Sales
            {
                InvNo = dto.InvNo,
                SalesDate = DateTime.Now,
                CustomerName = dto.CustomerName,
                Address = dto.Address,
                TelephoneNumber = dto.TelephoneNumber,
                SalesType = dto.SalesType
            };

            decimal totalAmount = 0;

            foreach (var lineDto in dto.SalesLines)
            {
                var product = await _context.tblProducts.FindAsync(lineDto.ProductID);
                if (product == null)
                    return BadRequest($"Product ID {lineDto.ProductID} not found.");
                if (product.Quantity < lineDto.Quantity)
                    return BadRequest($"Not enough stock for {product.ProductName}");

                // Reduce stock
                product.Quantity -= lineDto.Quantity;

                var line = new SalesLine
                {
                    ProductID = lineDto.ProductID,
                    Quantity = lineDto.Quantity,
                    UnitPrice = lineDto.UnitPrice,
                    Total = lineDto.Quantity * lineDto.UnitPrice,
                    Product = product // Assign Product
                };
                sale.SalesLines.Add(line);

                totalAmount += line.Total;
            }

            sale.Amount = totalAmount;

            _context.tblSales.Add(sale);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Sale saved successfully", saleID = sale.SalesID });
        }

        // DELETE: api/sales/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSale(int id)
        {
            var sale = await _context.tblSales
                .Include(s => s.SalesLines)
                .FirstOrDefaultAsync(s => s.SalesID == id);

            if (sale == null)
                return NotFound();

            // Optionally restore stock before deletion
            foreach (var line in sale.SalesLines)
            {
                var product = await _context.tblProducts.FindAsync(line.ProductID);
                if (product != null)
                {
                    product.Quantity += line.Quantity; // restore stock
                }
            }

            _context.tblSales.Remove(sale);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Sale deleted successfully" });
        }
    }
}
