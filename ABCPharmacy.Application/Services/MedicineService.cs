using ABCPharmacy.Domain.DTOs;
using ABCPharmacy.Infrastructure.Repositories;

namespace ABCPharmacy.Application.Services
{
    public class MedicineService : IMedicineService
    {
        private readonly IMedicineRepository _repository;

        public MedicineService(
            IMedicineRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<MedicineDto>>
            GetMedicinesAsync()
        {
            var medicines = await _repository.GetAllAsync();

            return medicines.Select(x => new MedicineDto
            {
                Id = x.Id,
                FullName = x.FullName,
                ExpiryDate = x.ExpiryDate,
                Quantity = x.Quantity,
                Price = x.Price,
                Brand = x.Brand
            });
        }



        public async Task<MedicineDto> GetMedicineAsync(Guid id)
        {
            var medicine = await _repository.GetByIdAsync(id);

            if (medicine == null)
                throw new InvalidOperationException("Medicine not found");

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
    }
}
