using System.ComponentModel.DataAnnotations;

namespace PharmacyManagementSystem.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Category { get; set; } = string.Empty;

        // Optional company name (not mandatory)
        public string? CompanyName { get; set; }

        [Range(0.01, 10000.00)]
        public decimal Price { get; set; }

        [Range(0, 10000)]
        public int StockQuantity { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Expiry Date")]
        public DateTime ExpiryDate { get; set; }

        [Display(Name = "Product Image URL / File Path")]
        public string? ImageUrl { get; set; }
    }
}