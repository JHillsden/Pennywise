using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Pennywise.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetCategories()
        {
            var categories = new List<string>
            {
                "Food",
                "Transport",
                "Entertainment",
                "Shopping",
                "Utilities"
            };

            return Ok(categories);
        }
    }
}
