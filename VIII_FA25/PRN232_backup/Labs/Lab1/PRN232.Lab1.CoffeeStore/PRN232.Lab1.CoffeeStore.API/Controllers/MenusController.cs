using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PRN232.Lab1.CoffeeStore.API.Models.RequestModel;
using PRN232.Lab1.CoffeeStore.API.Models.ResponseModel;
using PRN232.Lab1.CoffeeStore.Data;
using PRN232.Lab1.CoffeeStore.Data.Entities;

namespace PRN232.Lab1.CoffeeStore.API.Controllers
{
    [Route("api/menus")]
    [ApiController]
    public class MenusController : ControllerBase
    {
        private readonly MenuRepository _menuRepository;
        private readonly ProductInMenuRepository _productInMenuRepository;
        
        public MenusController(MenuRepository MenuRepository, ProductInMenuRepository ProductInMenuRepository)
        {
            _menuRepository = MenuRepository;
            _productInMenuRepository = ProductInMenuRepository;
        }

        [HttpGet]
        public async Task<ActionResult<List<MenuResponseModel>>> GetAllAsync()
        {
            try
            {
                var menus = await _menuRepository.GetAllMenus();
                var response = menus.Select(m => new MenuResponseModel
                {
                    MenuId = m.MenuId,
                    Name = m.Name,
                    FromDate = m.FromDate,
                    ToDate = m.ToDate
                }).ToList();

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}")
;
            }
        }

        [HttpGet("{id}")]
        [ActionName("GetById")]
        public async Task<ActionResult<MenuWithProductsResponseModel>> GetByIdAsync(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest("Invalid menu ID");
                }

                var menu = await _menuRepository.GetMenuById(id);
                if (menu == null)
                {
                    return NotFound($"Menu with ID {id} not found");
                }

                var response = new MenuWithProductsResponseModel
                {
                    MenuId = menu.MenuId,
                    Name = menu.Name,
                    FromDate = menu.FromDate,
                    ToDate = menu.ToDate,
                    Products = menu.ProductInMenus.Select(pm => new ProductQuantityResponseModel
                    {
                        ProductId = pm.Product.ProductId,
                        Name = pm.Product.Name,
                        Description = pm.Product.Description,
                        Price = pm.Product.Price,
                        CategoryId = pm.Product.CategoryId,
                        Quantity = pm.Quantity
                    }).ToList()
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<ActionResult<MenuResponseModel>> AddAsync([FromBody] AddMenuRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (request == null)
                {
                    return BadRequest("Request data is required");
                }

                if (request.Menu == null)
                {
                    return BadRequest("Menu data is required");
                }

                // Validate menu dates
                if (request.Menu.FromDate >= request.Menu.ToDate)
                {
                    return BadRequest("FromDate must be before ToDate");
                }

                if (string.IsNullOrWhiteSpace(request.Menu.Name))
                {
                    return BadRequest("Menu name is required");
                }

                // Validate products
                if (request.Products == null || !request.Products.Any())
                {
                    return BadRequest("At least one product is required");
                }

                foreach (var product in request.Products)
                {
                    if (product.ProductId <= 0)
                    {
                        return BadRequest($"Invalid ProductId: {product.ProductId}");
                    }
                }

                var newMenu = new Menu
                {
                    Name = request.Menu.Name,
                    FromDate = request.Menu.FromDate,
                    ToDate = request.Menu.ToDate
                };
                //trả về addedMenu để lấy MenuId
                var addedMenu = await _menuRepository.AddMenu(newMenu);

                foreach (var item in request.Products)
                {
                    await _productInMenuRepository.AddProductInMenu(addedMenu.MenuId, item.ProductId, item.Quantity);
                }

                //lấy sản phẩm vào menu
                var menuWithProducts = await _menuRepository.GetMenuById(addedMenu.MenuId);

                var response = new MenuWithProductsResponseModel

                {
                    MenuId = addedMenu.MenuId,
                    Name = addedMenu.Name,
                    FromDate = addedMenu.FromDate,
                    ToDate = addedMenu.ToDate,
                    Products = menuWithProducts.ProductInMenus.Select(pm => new ProductQuantityResponseModel
                    {
                        ProductId = pm.Product.ProductId,
                        Name = pm.Product.Name,
                        Description = pm.Product.Description,
                        Price = pm.Product.Price,
                        CategoryId = pm.Product.CategoryId,
                        Quantity = pm.Quantity
                    }).ToList()
                };

            //return Ok("Menu is created");
            return CreatedAtAction("GetById", new { id = response.MenuId }, response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<MenuWithProductsResponseModel>> UpdateAsync(int id, [FromBody] UpdateMenuRequest request)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest("Invalid menu ID");
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (request == null)
                {
                    return BadRequest("Request data is required");
                }

                if (request.Menu == null)
                {
                    return BadRequest("Menu data is required");
                }

                // Validate menu dates
                if (request.Menu.FromDate >= request.Menu.ToDate)
                {
                    return BadRequest("FromDate must be before ToDate");
                }

                if (string.IsNullOrWhiteSpace(request.Menu.Name))
                {
                    return BadRequest("Menu name is required");
                }

                // Validate products
                if (request.Products == null || !request.Products.Any())
                {
                    return BadRequest("At least one product is required");
                }

                foreach (var product in request.Products)
                {
                    if (product.ProductId <= 0)
                    {
                        return BadRequest($"Invalid ProductId: {product.ProductId}");
                    }
                }

                var existingMenu = await _menuRepository.GetMenuById(id);
                if (existingMenu == null)
                {
                    return NotFound($"Menu with ID {id} not found");
                }

                // Update menu properties
                existingMenu.Name = request.Menu.Name;
                existingMenu.FromDate = request.Menu.FromDate;
                existingMenu.ToDate = request.Menu.ToDate;

                var updatedMenu = await _menuRepository.UpdateMenu(existingMenu);

                // Delete existing ProductInMenu entries for this menu
                await _productInMenuRepository.DeleteProductInMenuByMenuId(id);

                // Add new ProductInMenu entries
                foreach (var item in request.Products)
                {
                    await _productInMenuRepository.AddProductInMenu(id, item.ProductId, item.Quantity);
                }

                // Get the updated menu with products
                var menuWithProducts = await _menuRepository.GetMenuById(id);

                var response = new MenuWithProductsResponseModel
                {
                    MenuId = menuWithProducts.MenuId,
                    Name = menuWithProducts.Name,
                    FromDate = menuWithProducts.FromDate,
                    ToDate = menuWithProducts.ToDate,
                    Products = menuWithProducts.ProductInMenus.Select(pm => new ProductQuantityResponseModel
                    {
                        ProductId = pm.Product.ProductId,
                        Name = pm.Product.Name,
                        Description = pm.Product.Description,
                        Price = pm.Product.Price,
                        CategoryId = pm.Product.CategoryId,
                        Quantity = pm.Quantity
                    }).ToList()
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteAsync(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest("Invalid menu ID");
                }

                var menu = await _menuRepository.GetMenuById(id);
                if (menu == null)
                {
                    return NotFound($"Menu with ID {id} not found");
                }

                await _productInMenuRepository.DeleteProductInMenuByMenuId(id);
                await _menuRepository.DeleteMenu(id);

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
