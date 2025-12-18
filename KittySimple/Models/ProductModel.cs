namespace KittySimple.Models
{
    public class ProductModel
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public decimal Stock { get; set; }
        public string Unit { get; set; }
        public decimal MinStock { get; set; }
        public decimal UnitPrice { get; set; }
        public string SupplierName { get; set; }
        public string SupplierPhone { get; set; }
        public string SupplierEmail { get; set; }
        public bool IsLowStock { get; set; }
    }
}