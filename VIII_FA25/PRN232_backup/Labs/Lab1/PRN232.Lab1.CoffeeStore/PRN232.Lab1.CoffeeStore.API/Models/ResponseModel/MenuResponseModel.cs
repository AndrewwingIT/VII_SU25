namespace PRN232.Lab1.CoffeeStore.API.Models.ResponseModel
{
    public class MenuResponseModel
    {
        public int MenuId { get; set; }

        public string Name { get; set; }

        public DateOnly FromDate { get; set; }

        public DateOnly ToDate { get; set; }
    }

    public class MenuWithProductsResponseModel
    {
        public int MenuId { get; set; }

        public string Name { get; set; }

        public DateOnly FromDate { get; set; }

        public DateOnly ToDate { get; set; }

        public List<ProductQuantityResponseModel> Products { get; set; } = new List<ProductQuantityResponseModel>();
    }
}
