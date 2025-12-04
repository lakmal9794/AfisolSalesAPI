using System;
using System.Collections.Generic;

namespace AfisolSales.Dtos
{
    public class SalesDto
    {
        public int SalesID { get; set; }
        public string InvNo { get; set; } = string.Empty;
        public DateTime SalesDate { get; set; }
        public decimal Amount { get; set; }
        public string? CustomerName { get; set; }
        public string? Address { get; set; }
        public string? TelephoneNumber { get; set; }
        public string? SalesType { get; set; }

        public List<SalesLineDto> SalesLines { get; set; } = new();
    }
}
