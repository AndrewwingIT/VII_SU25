using System.ComponentModel.DataAnnotations;

namespace PRN232.Lab1.CoffeeStore.API.Models.RequestModel
{
    public class MenuRequestModel
    {
        [Required(ErrorMessage = "Menu name is required")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Menu name must be between 1 and 100 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "FromDate is required")]
        public DateOnly FromDate { get; set; }

        [Required(ErrorMessage = "ToDate is required")]
        public DateOnly ToDate { get; set; }
    }

    public class ProductInMenuRequestModel
    {
        [Required(ErrorMessage = "ProductId is required")]
        [Range(1, int.MaxValue, ErrorMessage = "ProductId must be greater than 0")]
        public int ProductId { get; set; }

        //public int MenuId { get; set; }

        //[Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        //public decimal Price { get; set; }

        [Required(ErrorMessage = "Quantity is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than 0")]
        public int Quantity { get; set; }
    }

    public class AddMenuRequest
    {
        [Required(ErrorMessage = "Menu data is required")]
        public MenuRequestModel Menu { get; set; }

        [Required(ErrorMessage = "Products list is required")]
        [MinLength(1, ErrorMessage = "At least one product is required")]
        public List<ProductInMenuRequestModel> Products { get; set; }
    }

    public class UpdateMenuRequest
    {
        [Required(ErrorMessage = "Menu data is required")]
        public MenuRequestModel Menu { get; set; }

        [Required(ErrorMessage = "Products list is required")]
        [MinLength(1, ErrorMessage = "At least one product is required")]
        public List<ProductInMenuRequestModel> Products { get; set; }
    }
}
