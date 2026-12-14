using Microsoft.AspNetCore.Mvc;
using Pennywise.API.Models;
using Pennywise.API.DTOs;
using Pennywise.API.Data;
using Microsoft.EntityFrameworkCore;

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
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _context.Categories.ToListAsync();
            return Ok(categories);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryDto categoryDto)
        {
            Category category = new Category
            {                
                Name = categoryDto.Name,
                Description = categoryDto.Description
            };
            
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetCategory), new {id = category.Id}, category);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategory(int id)
        {
            var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
            {
                return NotFound();
            }

            return Ok(category);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory(int id, [FromBody] UpdateCategoryDto updateCategoryDto)
        {
            var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);

            if(category == null)
            {
                return NotFound();
            }

            category.Name = updateCategoryDto.Name;
            category.Description = updateCategoryDto.Description;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
            {
                return NotFound();
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return NoContent();
        }




    }
    
}
