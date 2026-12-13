using System.ComponentModel.DataAnnotations;

namespace Pennywise.API.DTOs
{
    public class UpdateCategoryDto
    {
        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [StringLength(200)]
        public string Description { get; set; } = string.Empty;



    }
}
