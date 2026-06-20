using System.ComponentModel.DataAnnotations;

namespace ABCPharmacy.Domain.DTOs
{
    public class UpdateMedicineDto
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string FullName { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string Notes { get; set; } = string.Empty;

        [Required]
        public DateTime ExpiryDate { get; set; }

        [Range(0, int.MaxValue)]
        public int Quantity { get; set; }

        [Range(typeof(decimal), "0.01", "9999999.99")]
        public decimal Price { get; set; }

        [Required]
        [MaxLength(100)]
        public string Brand { get; set; } = string.Empty;
    }
}
