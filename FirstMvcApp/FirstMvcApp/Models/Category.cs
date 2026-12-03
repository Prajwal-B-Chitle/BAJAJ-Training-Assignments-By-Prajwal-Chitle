using System.ComponentModel.DataAnnotations;
namespace FirstMvcApp.Models;

public class Category
{

    public int CategoryId { get; set; }
    [Required(ErrorMessage ="Category Name is a required Field")]
    [MinLength(4,ErrorMessage ="Category Name must be minimum 4 Characters long")]
    [MaxLength(50,ErrorMessage ="Category Name must not exceed 50 Characters")]
    public String CategoryName { get; set; } = string.Empty;
    [MinLength(4, ErrorMessage = "Category Name must be minimum 4 Characters long")]
    [MaxLength(200, ErrorMessage = "Category Name must not exceed 200 Characters")]

    public string Description { get; set; } = string.Empty;

}
