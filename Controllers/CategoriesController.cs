using Microsoft.AspNetCore.Mvc;
using Pennywise.API.Models;
using Pennywise.API.DTOs;
using Pennywise.API.Data;

namespace Pennywise.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly PennywiseDbContext _context;

        public CategoriesController(PennywiseDbContext context)
        {
            _context = context;
        }

        private static readonly List<Category> _Categories = new()
        {
            new Category { Id = 1, Name = "Food", Description = "Groceries and dining"},
            new Category { Id = 2, Name = "Transport", Description = "Public transport and fuel"}
        };

        [HttpGet]
        public IActionResult GetCategories()
        {            
            return Ok(_Categories);
        }

        [HttpPost]
        public IActionResult CreateCategory([FromBody] CreateCategoryDto categoryDto)
        {
            Category category = new Category
            {
                Id = _Categories.Count + 1,
                Name = categoryDto.Name,
                Description = categoryDto.Description
            };
            
            _Categories.Add(category);
            return CreatedAtAction(nameof(GetCategory), new {id = category.Id}, category);
        }


        [HttpGet("{id}")]
        public IActionResult GetCategory(int id)
        {
            var category = _Categories.FirstOrDefault(c => c.Id == id);

            if (category == null)
            {
                return NotFound();
            }

            return Ok(category);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateCategory(int id, [FromBody] UpdateCategoryDto updateCategoryDto)
        {
            var category = _Categories.FirstOrDefault(c => c.Id == id);

            if(category == null)
            {
                return NotFound();
            }

            category.Name = updateCategoryDto.Name;
            category.Description = updateCategoryDto.Description;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteCategory(int id)
        {
            var category = _Categories.FirstOrDefault(c => c.Id == id);

            if (category == null)
            {
                return NotFound();
            }

            _Categories.Remove(category);
            return NoContent();
        }




    }
    
}
