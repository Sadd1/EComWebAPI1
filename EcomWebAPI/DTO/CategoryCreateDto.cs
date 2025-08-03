using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;


public class CategoryCreateDto
{
    [Required(ErrorMessage = "category name is required")]
    [StringLength(50,MinimumLength =2,ErrorMessage ="category name must be at between 2 and 100  character")]
   
    public string Name { get; set; } = string.Empty;


    [StringLength(50, MinimumLength = 2, ErrorMessage = "Category description cannot exceed 500 character")]
    public string Description { get; set; } = string.Empty ;
    
}
 