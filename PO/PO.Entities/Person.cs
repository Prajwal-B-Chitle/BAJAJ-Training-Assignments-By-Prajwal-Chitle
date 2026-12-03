using System.ComponentModel.DataAnnotations;

namespace PO.Entities;

public abstract class Person : BaseEntity
{

    [Required(ErrorMessage ="Contack Name is a Required Field!")]
    [MaxLength(100 , ErrorMessage ="Contact Name can't exceed 100 Characters")]
    public string ContactName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Address Name is a Required Field!")]
    [MaxLength(300, ErrorMessage = "Address Name can't exceed 300 Characters")]
    public string Address { get; set; } = string.Empty;

    [Required(ErrorMessage = "City Name is a Required Field!")]
    [MaxLength(100, ErrorMessage = "City Name can't exceed 100 Characters")]
    public string City { get; set; }

}
