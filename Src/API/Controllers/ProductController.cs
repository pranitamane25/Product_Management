using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Product_Management.Application.DTOs;
using Product_Management.Application.Interfaces;

namespace Product_Management.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductController(IProductService productService)
    {
        _productService = productService;
    }

    // GET: api/Product
    [HttpGet]
    public async Task<IActionResult> GetAllProducts()
    {
        var products = await _productService.GetAllProductsAsync();

        return Ok(new
        {
            Success = true,
            Message = "Products retrieved successfully.",
            Data = products
        });
    }

    // GET: api/Product/5
    [HttpGet("{id}")]
    public async Task<IActionResult> GetProductById(int id)
    {
        var product = await _productService.GetProductByIdAsync(id);

        if (product == null)
        {
            return NotFound(new
            {
                Success = false,
                Message = $"Product with Id {id} not found."
            });
        }

        return Ok(new
        {
            Success = true,
            Message = "Product retrieved successfully.",
            Data = product
        });
    }

    // POST: api/Product
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> CreateProduct(CreateProductDto createProductDto)
    {
        var product = await _productService.CreateProductAsync(createProductDto);

        return CreatedAtAction(
            nameof(GetProductById),
            new { id = product.Id },
            new
            {
                Success = true,
                Message = "Product created successfully.",
                Data = product
            });
    }

    // PUT: api/Product/5
    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProduct(int id, UpdateProductDto updateProductDto)
    {
        var updated = await _productService.UpdateProductAsync(id, updateProductDto);

        if (!updated)
        {
            return NotFound(new
            {
                Success = false,
                Message = $"Product with Id {id} not found."
            });
        }

        return Ok(new
        {
            Success = true,
            Message = "Product updated successfully."
        });
    }

    // DELETE: api/Product/5
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var deleted = await _productService.DeleteProductAsync(id);

        if (!deleted)
        {
            return NotFound(new
            {
                Success = false,
                Message = $"Product with Id {id} not found."
            });
        }

        return Ok(new
        {
            Success = true,
            Message = "Product deleted successfully."
        });
    }
}