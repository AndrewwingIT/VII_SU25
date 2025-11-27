using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRN232.Lab2.CoffeeStore.Repositories.Basics
{
    internal class UnitOfWork
    {
        //        PRN232.Lab2.CoffeeStore.Repositories/
        //├── Basic/
        //│   ├── GenericRepository.cs(đã có)
        //│   └── UnitOfWork.cs(cần tạo)
        //├── Interfaces/
        //│   ├── IGenericRepository.cs(cần tạo)
        //│   ├── IUnitOfWork.cs(cần tạo)
        //│   ├── ICategoryRepository.cs(cần tạo)
        //│   ├── IProductRepository.cs(cần tạo)
        //│   ├── IOrderRepository.cs(cần tạo)
        //│   ├── IOrderDetailRepository.cs(cần tạo)
        //│   ├── IPaymentRepository.cs(cần tạo)
        //│   └── IUserRepository.cs(cần tạo)
        //├── Implementations/
        //│   ├── CategoryRepository.cs(cần tạo)
        //│   ├── ProductRepository.cs(cần tạo)
        //│   ├── OrderRepository.cs(cần tạo)
        //│   ├── OrderDetailRepository.cs(cần tạo)
        //│   ├── PaymentRepository.cs(cần tạo)
        //│   └── UserRepository.cs(cần tạo)
        //├── Models/ (đã có Entity Models từ DB)
        //│   ├── Category.cs
        //│   ├── Product.cs
        //│   ├── Order.cs
        //│   ├── OrderDetail.cs
        //│   ├── Payment.cs
        //│   ├── User.cs
        //│   └── RefreshToken.cs
        //└── CoffeeStoreLab2Context.cs(đã có)

        //        PRN232.Lab2.CoffeeStore.Services/
        //├── Models/
        //│   ├── BusinessModels/
        //│   │   ├── CategoryBM.cs(cần tạo)
        //│   │   ├── ProductBM.cs(cần tạo)
        //│   │   ├── OrderBM.cs(cần tạo)
        //│   │   ├── OrderDetailBM.cs(cần tạo)
        //│   │   ├── PaymentBM.cs(cần tạo)
        //│   │   └── UserBM.cs(cần tạo)
        //│   └── Common/
        //│       ├── PagingModel.cs(cần tạo)
        //│       ├── SearchModel.cs(cần tạo)
        //│       └── SortModel.cs(cần tạo)
        //├── Interfaces/
        //│   ├── ICategoryService.cs(cần tạo)
        //│   ├── IProductService.cs(cần tạo)
        //│   ├── IOrderService.cs(cần tạo)
        //│   ├── IOrderDetailService.cs(cần tạo)
        //│   ├── IPaymentService.cs(cần tạo)
        //│   ├── IUserService.cs(cần tạo)
        //│   └── IAuthService.cs(cần tạo)
        //├── Implementations/
        //│   ├── CategoryService.cs(cần tạo)
        //│   ├── ProductService.cs(cần tạo)
        //│   ├── OrderService.cs(cần tạo)
        //│   ├── OrderDetailService.cs(cần tạo)
        //│   ├── PaymentService.cs(cần tạo)
        //│   ├── UserService.cs(cần tạo)
        //│   └── AuthService.cs(cần tạo)
        //└── Mappings/
        //    └── MappingProfile.cs(cần tạo - sử dụng AutoMapper)

        //        PRN232.Lab2.CoffeeStore.API/
        //├── Controllers/
        //│   ├── AuthController.cs(cần tạo)
        //│   ├── CategoriesController.cs(cần tạo)
        //│   ├── ProductsController.cs(cần tạo)
        //│   ├── OrdersController.cs(cần tạo)
        //│   ├── OrderDetailsController.cs(cần tạo)
        //│   └── PaymentsController.cs(cần tạo)
        //├── Models/
        //│   ├── RequestModels/
        //│   │   ├── Auth/
        //│   │   │   ├── LoginRequest.cs(cần tạo)
        //│   │   │   ├── RegisterRequest.cs(cần tạo)
        //│   │   │   └── RefreshTokenRequest.cs(cần tạo)
        //│   │   ├── CategoryCreateRequest.cs(cần tạo)
        //│   │   ├── CategoryUpdateRequest.cs(cần tạo)
        //│   │   ├── ProductCreateRequest.cs(cần tạo)
        //│   │   ├── ProductUpdateRequest.cs(cần tạo)
        //│   │   ├── OrderCreateRequest.cs(cần tạo)
        //│   │   └── OrderUpdateRequest.cs(cần tạo)
        //│   ├── ResponseModels/
        //│   │   ├── Auth/
        //│   │   │   ├── LoginResponse.cs(cần tạo)
        //│   │   │   └── RefreshTokenResponse.cs(cần tạo)
        //│   │   ├── CategoryResponse.cs(cần tạo)
        //│   │   ├── ProductResponse.cs(cần tạo)
        //│   │   ├── OrderResponse.cs(cần tạo)
        //│   │   ├── OrderDetailResponse.cs(cần tạo)
        //│   │   └── PaymentResponse.cs(cần tạo)
        //│   └── Common/
        //│       ├── ApiResponse.cs(cần tạo)
        //│       ├── PagedResult.cs(cần tạo)
        //│       └── ErrorResponse.cs(cần tạo)
        //├── Middlewares/
        //│   ├── AuthenticationMiddleware.cs(cần tạo)
        //│   ├── ExceptionHandlingMiddleware.cs(cần tạo)
        //│   └── ContentNegotiationMiddleware.cs(cần tạo)
        //├── Configurations/
        //│   ├── JwtConfiguration.cs(cần tạo)
        //│   ├── SwaggerConfiguration.cs(cần tạo)
        //│   └── ServiceConfiguration.cs(cần tạo)
        //├── Mappings/
        //│   └── ApiMappingProfile.cs(cần tạo)
        //├── appsettings.json(cần cập nhật)
        //├── appsettings.Development.json(cần cập nhật)
        //└── Program.cs(cần cập nhật)

    }
}
