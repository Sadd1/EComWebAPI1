using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/categories/")]
public class CategoryController : ControllerBase
{
    private static List<Category> categories = new List<Category>();

    // GET: /api/categories
    [HttpGet]
    public IActionResult GetCategories([FromQuery] string searchValue = "")
    {
        var filteredCategories = string.IsNullOrEmpty(searchValue)
            ? categories
            : categories.Where(c =>
                !string.IsNullOrEmpty(c.Name) &&
                c.Name.Contains(searchValue, StringComparison.OrdinalIgnoreCase)).ToList();

        var categoryList = filteredCategories.Select(c => new CategoryReadDto
        {
            CategoryId = c.CategoryId,
            name = c.Name,
            Description = c.Description,
            CreatedAt = c.CreatedAt
        }).ToList();

        return Ok(ApiResponse<List<CategoryReadDto>>.SuccessResponse(categoryList, 200, "Categories returned successfully"));
    }

    // POST: /api/categories
    [HttpPost]
    public IActionResult CreateCategories([FromBody] CategoryCreateDto categoryData)
    {
        var newCategory = new Category
        {
            CategoryId = Guid.NewGuid(),
            Name = categoryData.Name,
            Description = categoryData.Description,
            CreatedAt = DateTime.UtcNow
        };

        categories.Add(newCategory);

        var categoryReadDto = new CategoryReadDto
        {
            CategoryId = newCategory.CategoryId,
            name = newCategory.Name,
            Description = newCategory.Description,
            CreatedAt = newCategory.CreatedAt
        };

        return Created($"/api/categories/{newCategory.CategoryId}",
            ApiResponse<CategoryReadDto>.SuccessResponse(categoryReadDto, 201, "Category created successfully"));
    }

    // DELETE: /api/categories/{categoryId}
    [HttpDelete("{categoryId:Guid}")]
    public IActionResult DeleteCategorieById(Guid categoryId)
    {
        var foundCategory = categories.FirstOrDefault(c => c.CategoryId == categoryId);
        if (foundCategory == null)
        {
            return NotFound("Category with that ID does not exist.");
        }

        categories.Remove(foundCategory);
        return NoContent();
    }

    // PUT: /api/categories/{categoryId}
    [HttpPut("{categoryId:Guid}")]
    public IActionResult UpdateCategoriesById(Guid categoryId, [FromBody] CategoryUpdateDto categoryData)
    {
        if (categoryData == null)
        {
            return BadRequest("Category data is missing.");
        }

        var foundCategory = categories.FirstOrDefault(c => c.CategoryId == categoryId);
        if (foundCategory == null)
        {
            return NotFound("Category with that ID does not exist.");
        }

        if (!string.IsNullOrEmpty(categoryData.Name))
        {
            if (categoryData.Name.Length >= 2)
            {
                foundCategory.Name = categoryData.Name;
            }
            else
            {
                return BadRequest("Category name must be at least 2 characters.");
            }
        }

        if (!string.IsNullOrWhiteSpace(categoryData.Description))
        {
            foundCategory.Description = categoryData.Description;
        }

        return NoContent();
    }
}
