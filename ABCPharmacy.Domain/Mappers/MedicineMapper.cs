using ABCPharmacy.Domain.DTOs;
using ABCPharmacy.Domain.Models;

namespace ABCPharmacy.Domain.Mappers
{
    public static class MedicineMapper
    {
        public static MedicineDto ToDto(this Medicine medicine)
        {
            return new MedicineDto
            {
                Id = medicine.Id,
                FullName = medicine.FullName,
                ExpiryDate = medicine.ExpiryDate,
                Quantity = medicine.Quantity,
                Price = medicine.Price,
                Brand = medicine.Brand
            };
        }

        public static Medicine ToEntity(this CreateMedicineDto dto)
        {
            return new Medicine
            {
                Id = Guid.NewGuid(),
                FullName = dto.FullName,
                Notes = dto.Notes,
                ExpiryDate = dto.ExpiryDate,
                Quantity = dto.Quantity,
                Price = dto.Price,
                Brand = dto.Brand
            };
        }
    }
}
