using System.ComponentModel.DataAnnotations;

namespace Modelvalidation.Models
{
    public class Product
    {
        public int Id { get; set; }


        [Required(ErrorMessage="Name is required")]
        [StringLength(500,MinimumLength=3,ErrorMessage ="Name must be Contain characters between 3-500 ")]
        public string Name { get; set; }


        [Required (ErrorMessage ="Price is required")]
        [Range(1,5000,ErrorMessage =("Price must be between 1 and 5000"))]
        public decimal Price { get; set; }


        [Required(ErrorMessage ="Category is required")]
        public string Category { get; set; }
    }
}
