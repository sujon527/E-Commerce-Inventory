using ECommerce.Application.DTOs;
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
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryRepository _categories;
        private readonly IProductRepository _products;
        private readonly IUnitOfWork _uow;


        public CategoriesController(ICategoryRepository categories, IProductRepository products, IUnitOfWork uow)
        { _categories = categories; _products = products; _uow = uow; }


        [HttpPost]
        public async Task<ActionResult<CategoryResponse>> Create([FromBody] CreateCategoryRequest req, CancellationToken ct)
        {
            if (await _categories.Query(c => c.Name == req.Name).AnyAsync(ct))
                throw new InvalidOperationException("Category name must be unique.");


            var entity = new Category { Name = req.Name, Description = req.Description };
            await _categories.AddAsync(entity, ct);
            await _uow.SaveChangesAsync(ct);
            return CreatedAtAction(nameof(GetById), new { id = entity.Id }, new CategoryResponse(entity.Id, entity.Name, entity.Description, 0));
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryResponse>>> List(CancellationToken ct)
        {
            var cats = await _categories.Query().AsNoTracking().ToListAsync(ct);
            var counts = await _products.Query().GroupBy(p => p.CategoryId).Select(g => new { g.Key, Count = g.Count() }).ToListAsync(ct);
            var res = cats.Select(c => new CategoryResponse(c.Id, c.Name, c.Description, counts.SingleOrDefault(x => x.Key == c.Id)?.Count ?? 0));
            return Ok(res);
        }


        [HttpGet("{id:guid}")]
        public async Task<ActionResult<CategoryResponse>> GetById(Guid id, CancellationToken ct)
        {
            var c = await _categories.GetByIdAsync(id, ct) ?? throw new KeyNotFoundException("Category not found");
            var count = await _products.Query(p => p.CategoryId == id).CountAsync(ct);
            return Ok(new CategoryResponse(c.Id, c.Name, c.Description, count));
        }


        [HttpPut("{id:guid}")]
        public async Task<ActionResult<CategoryResponse>> Update(Guid id, [FromBody] UpdateCategoryRequest req, CancellationToken ct)
        {
            var c = await _categories.GetByIdAsync(id, ct) ?? throw new KeyNotFoundException("Category not found");
            if (!string.Equals(c.Name, req.Name, StringComparison.OrdinalIgnoreCase) && await _categories.Query(x => x.Name == req.Name).AnyAsync(ct))
                throw new InvalidOperationException("Category name must be unique.");


            c.Name = req.Name; c.Description = req.Description; c.UpdatedAt = DateTime.UtcNow;
            _categories.Update(c);
            await _uow.SaveChangesAsync(ct);
            var count = await _products.Query(p => p.CategoryId == id).CountAsync(ct);
            return Ok(new CategoryResponse(c.Id, c.Name, c.Description, count));
        }


        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        {
            var c = await _categories.GetByIdAsync(id, ct) ?? throw new KeyNotFoundException("Category not found");
            var hasProducts = await _products.Query(p => p.CategoryId == id).AnyAsync(ct);
            if (hasProducts) return Conflict(new { message = "Cannot delete category with linked products" });
            _categories.Remove(c);
            await _uow.SaveChangesAsync(ct);
            return NoContent();
        }
    }
}
