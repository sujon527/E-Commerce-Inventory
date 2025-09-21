using ECommerce.Application.DTOs;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly IProductRepository _products;
        private readonly ICategoryRepository _categories;
        private readonly IUnitOfWork _uow;
        private readonly IFileStorage _files;
        public async Task<ActionResult<ProductResponse>> GetById(Guid id, CancellationToken ct)
        {
            var product = await _products.QueryWithCategory().AsNoTracking().SingleOrDefaultAsync(p => p.Id == id, ct)
            ?? throw new KeyNotFoundException("Product not found");
            return Ok(Map(product, product.Category.Name, HttpContext));
        }


    [HttpPut("{id:guid}")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<ProductResponse>> Update(Guid id, [FromForm] UpdateProductRequest req, CancellationToken ct)
    {
        var product = await _products.GetByIdAsync(id, ct) ?? throw new KeyNotFoundException("Product not found");
        if (req.CategoryId != Guid.Empty)
        {
            var exists = await _categories.GetByIdAsync(req.CategoryId, ct);
            if (exists is null) throw new KeyNotFoundException("Category not found");
            product.CategoryId = req.CategoryId;
        }
        product.Name = req.Name; product.Description = req.Description; product.Price = req.Price; product.Stock = req.Stock; product.UpdatedAt = DateTime.UtcNow;


        if (req.ImageFile is not null) product.ImagePath = await _files.SaveAsync(req.ImageFile, ct);
        else if (!string.IsNullOrWhiteSpace(req.ImageBase64)) product.ImagePath = await _files.SaveBase64Async(req.ImageBase64, req.Name, ct);


        _products.Update(product);
        await _uow.SaveChangesAsync(ct);


        var category = await _categories.GetByIdAsync(product.CategoryId, ct) ?? throw new KeyNotFoundException("Category not found");
        return Ok(Map(product, category.Name, HttpContext));
    }


    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var product = await _products.GetByIdAsync(id, ct) ?? throw new KeyNotFoundException("Product not found");
        _products.Remove(product);
        await _uow.SaveChangesAsync(ct);
        return NoContent();
    }


    private static ProductResponse Map(Product p, string categoryName, HttpContext http)
    {
        var baseUrl = $"{http.Request.Scheme}://{http.Request.Host}";
        var imageUrl = string.IsNullOrWhiteSpace(p.ImagePath) ? null : baseUrl + p.ImagePath;
        return new ProductResponse(p.Id, p.Name, p.Description, p.Price, p.Stock, p.CategoryId, categoryName, imageUrl);
    }
   }
}
