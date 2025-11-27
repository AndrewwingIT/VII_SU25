namespace PRN232.Lab1.CoffeeStore.API.Models.ResponseModel
{
    public class ProductResponseModel
    {
        public int ProductId { get; set; }

        public string Name { get; set; }

        public decimal Price { get; set; }

        public string Description { get; set; }

        public int CategoryId { get; set; }
    }

    public class ProductQuantityResponseModel : ProductResponseModel
    {
        public int Quantity { get; set; }
    }
}
