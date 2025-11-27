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
    [Route("api/products")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ProductRepository _productRepository;

        public ProductsController(ProductRepository ProductRepository)
        {
            _productRepository = ProductRepository;
        }

        [HttpGet]
        public async Task<ActionResult<List<ProductResponseModel>>> GetAllAsync()
        {
            try
            {
                var products = await _productRepository.GetAllProducts();
                var response = products.Select(p => new ProductResponseModel
                {
                    ProductId = p.ProductId,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    CategoryId = p.CategoryId
                }).ToList();

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        [ActionName("GetById")]
        public async Task<ActionResult<ProductResponseModel>> GetByIdAsync(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest("Invalid product ID");
                }

                var product = await _productRepository.GetProductById(id);
                if (product == null)
                {
                    return NotFound($"Product with ID {id} not found");
                }

                var response = new ProductResponseModel
                {
                    ProductId = product.ProductId,
                    Name = product.Name,
                    Description = product.Description,
                    Price = product.Price,
                    CategoryId = product.CategoryId
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<ActionResult<ProductResponseModel>> AddAsync([FromBody] ProductRequestModel product)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (product == null)
                {
                    return BadRequest("Product data is required");
                }

                var newProduct = new Product
                {
                    Name = product.Name,
                    Description = product.Description,
                    Price = product.Price,
                    CategoryId = product.CategoryId
                };

                var addedProduct = await _productRepository.AddProduct(newProduct);

                var response = new ProductResponseModel
                { 
                    ProductId = addedProduct.ProductId,
                    Name = addedProduct.Name,
                    Description = addedProduct.Description,
                    Price = addedProduct.Price,
                    CategoryId = addedProduct.CategoryId
                };

                return CreatedAtAction("GetById", new { id = response.ProductId }, response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateAsync(int id, [FromBody] ProductRequestModel product)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest("Invalid product ID");
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (product == null)
                {
                    return BadRequest("Product data is required");
                }

                var existingProduct = await _productRepository.GetProductById(id);
                if (existingProduct == null)
                {
                    return NotFound($"Product with ID {id} not found");
                }

                existingProduct.Name = product.Name;
                existingProduct.Description = product.Description;
                existingProduct.Price = product.Price;
                existingProduct.CategoryId = product.CategoryId;

                await _productRepository.UpdateProduct(existingProduct);

                return NoContent();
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
                    return BadRequest("Invalid product ID");
                }

                var existingProduct = await _productRepository.GetProductById(id);
                if (existingProduct == null)
                {
                    return NotFound($"Product with ID {id} not found");
                }

                await _productRepository.DeleteProduct(id);

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
