namespace AfisolSales.Dtos
{
    public class CreateSalesDto
    {
        public string InvNo { get; set; }
        public DateTime SalesDate { get; set; }
        public decimal Amount { get; set; }
        public string? CustomerName { get; set; }
        public string? Address { get; set; }
        public string? TelephoneNumber { get; set; }
        public string? SalesType { get; set; }

        public List<CreateSalesLineDto> SalesLines { get; set; }
    }

    public class CreateSalesLineDto
    {
        public int ProductID { get; set; }     // ✔ FIXED
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string? ProductName { get; set; } // optional
    }
}
