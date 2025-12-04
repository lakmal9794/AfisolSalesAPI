namespace AfisolSales.Dtos
{
    public class SalesLineDto
    {
        public int SalesLineID { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Total { get; set; }
    }
}
