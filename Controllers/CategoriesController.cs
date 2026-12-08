using Microsoft.AspNetCore.Mvc;
using Pennywise.API.Models;

namespace Pennywise.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {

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
        public IActionResult CreateCategory([FromBody] Category category)
        {
            category.Id = _Categories.Count + 1;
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

    }
    
}
