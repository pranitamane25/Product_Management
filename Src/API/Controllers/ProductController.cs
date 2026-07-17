using Microsoft.AspNetCore.Mvc;
using Product_Management.Application.DTOs;
using Product_Management.Application.Interfaces;

namespace Product_Management.API.Controllers;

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
        return Ok(products);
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
                Message = $"Product with Id {id} not found."
            });
        }

        return Ok(product);
    }

    // POST: api/Product
    [HttpPost]
    public async Task<IActionResult> CreateProduct(CreateProductDto createProductDto)
    {
        var product = await _productService.CreateProductAsync(createProductDto);

        return CreatedAtAction(
            nameof(GetProductById),
            new { id = product.Id },
            product);
    }

    // PUT: api/Product/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProduct(int id, UpdateProductDto updateProductDto)
    {
        var updated = await _productService.UpdateProductAsync(id, updateProductDto);

        if (!updated)
        {
            return NotFound(new
            {
                Message = $"Product with Id {id} not found."
            });
        }

        return Ok(new
        {
            Message = "Product updated successfully."
        });
    }

    // DELETE: api/Product/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var deleted = await _productService.DeleteProductAsync(id);

        if (!deleted)
        {
            return NotFound(new
            {
                Message = $"Product with Id {id} not found."
            });
        }

        return Ok(new
        {
            Message = "Product deleted successfully."
        });
    }
}