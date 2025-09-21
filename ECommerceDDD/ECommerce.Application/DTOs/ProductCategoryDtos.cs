using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace ECommerce.Application.DTOs
{
    public class CreateProductRequest
    {
        [Required] public string Name { get; set; } = default!;
        public string? Description { get; set; }
        [Range(0, double.MaxValue)] public decimal Price { get; set; }
        [Range(0, int.MaxValue)] public int Stock { get; set; }
        [Required] public Guid CategoryId { get; set; }
        // Optional image
        public IFormFile? ImageFile { get; set; }
        public string? ImageBase64 { get; set; }
    }


    public class UpdateProductRequest : CreateProductRequest { }


    public record ProductResponse(
    Guid Id, string Name, string? Description, decimal Price, int Stock,
    Guid CategoryId, string CategoryName, string? ImageUrl
    );


    public record PagedResult<T>(IEnumerable<T> Items, int Page, int Limit, int Total, int TotalPages);


    public class CreateCategoryRequest
    {
        [Required] public string Name { get; set; } = default!;
        public string? Description { get; set; }
    }


    public class UpdateCategoryRequest : CreateCategoryRequest { }


    public record CategoryResponse(Guid Id, string Name, string? Description, int ProductCount);
}
