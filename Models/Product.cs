using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace WebApplication7.Models
{
    [Table("myproducts")]
    public class Product
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }

        [Required(ErrorMessage ="Name of the product is required")]
        public string name { get; set; }
        [Required(ErrorMessage ="Stock of the product is required")]
        public double stock { get; set; }

        [Required(ErrorMessage ="Price per unit of the Product is required")]
        public double price { get; set; }

        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; } 
    }
} 
