using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AfisolSales.Models
{
    [Table("tblSales")]
    public class Sales
    {
        [Key]
        public int SalesID { get; set; }

        [Required]
        public string InvNo { get; set; } = string.Empty;

        public DateTime SalesDate { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Amount { get; set; }

        public string? CustomerName { get; set; }
        public string? Address { get; set; }
        public string? TelephoneNumber { get; set; }
        public string? SalesType { get; set; }

        // Navigation Property → One Sale Has Many SalesLines
        public List<SalesLine> SalesLines { get; set; } = new();
    }
}
