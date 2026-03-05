using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Agri_EnergyConnect.Models
{
    public class FarmerProduct
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "Farmer Email")]
        public string? FarmerEmail { get; set; }

        [Required]
        [StringLength(150)]
        [Display(Name = "Product Name")]
        public string ProductName { get; set; }

        [Required]
        [StringLength(500)]
        public string Description { get; set; }

        [Required]
        [StringLength(100)]
        public string Category { get; set; }

        [Required]
        [DataType(DataType.Currency)]
        public decimal Price { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Production Date")] 
        public DateTime ProductionDate { get; set; }
    }
}  
