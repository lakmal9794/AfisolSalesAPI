using AfisolSales.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class SalesLine
{
    [Key]
    public int SalesLineID { get; set; }

    [ForeignKey("Sales")]
    public int SalesID { get; set; }

    [ForeignKey("Product")]
    public int ProductID { get; set; }

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal UnitPrice { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal Total { get; set; }

    public Sales? Sales { get; set; }
    public Product? Product { get; set; }
}
