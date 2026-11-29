using auto.ecom.api.Model;
using auto.ecom.api.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Infrastructure;
using System.Threading.Tasks;

namespace auto.ecom.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<ActionResult> GetCategories(CancellationToken cancellationToken)
        {
            var categories = await _categoryService.GetAllCategoryAsync(cancellationToken);
            return Ok(categories);
        }
        [HttpGet]
        [Route("{id}")]
        public async Task<ActionResult<Category?>> GetCategoryByIdAsync(int id, CancellationToken cancellationToken)
        {
            var category = await _categoryService.GetCategoryByIdAsync(id, cancellationToken);
            return Ok(category);
        }
        [HttpPost]
        public async Task<ActionResult<Category>> CreateCategoryAsync(Category category, CancellationToken cancellationToken)
        {
            var createdCategory = await _categoryService.CreateCategoryAsync(category, cancellationToken);
            return Ok(createdCategory);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Category>> UpdateCategoryAsync(int id, Category category, CancellationToken cancellationToken)
        {
            var updatedCategory = await _categoryService.UpdateCategoryAsync(id, category, cancellationToken);
            if (updatedCategory is null)
            {
                return NotFound();
            }
            return Ok(updatedCategory);
        }

        [HttpDelete("id")]
        public async Task<IActionResult> DeleteCategoryAsync(int id, CancellationToken cancellationToken)
        {
            var result = await _categoryService.DeleteCategoryAsync(id, cancellationToken);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
