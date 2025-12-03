namespace Identity.WebUi.Modules.Productos.Models
{
    public class ProductDto
    {
        public Guid Id { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal Precio { get; set; } = 0;
        public int Stock { get; set; } = 0;

    }
}
