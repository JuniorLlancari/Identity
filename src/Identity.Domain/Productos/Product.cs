using Identity.Domain.Abstracciones;

namespace Identity.Domain.Productos
{
    public class Product : Entity
    {

        public string ProductName { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }

        public Product()
        {
            
        }

        public Product(Guid productId, string productName , decimal precio, int stock) : base(productId)
        {
           ProductName = productName;
           Stock = stock;
           Precio = precio;
        }


        public void Update(string productName, decimal precio, int stock)
        {
            ProductName = productName;
            Precio = precio;
            Stock = stock;
        }

        public static Product Create(string productName, decimal precio, int stock)
        {
            return new Product(Guid.NewGuid(), productName, precio, stock);
        }

    }
}
