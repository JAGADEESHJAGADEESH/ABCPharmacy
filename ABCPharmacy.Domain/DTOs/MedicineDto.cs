namespace ABCPharmacy.Domain.DTOs
{
    public class MedicineDto
    {
        public Guid Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public DateTime ExpiryDate { get; set; }

        public int Quantity { get; set; }

        public decimal Price { get; set; }

        public string Brand { get; set; } = string.Empty;

        // Computed properties for UI indications
        public bool IsExpiringSoon =>
            ExpiryDate <= DateTime.UtcNow.AddDays(30);

        public bool IsLowStock =>
            Quantity < 10;
    }
}
