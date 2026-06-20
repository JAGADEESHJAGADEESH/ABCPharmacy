using ABCPharmacy.Domain.DTOs;

namespace ABCPharmacy.Application.Services
{
    public interface IMedicineService
    {
        Task<IEnumerable<MedicineDto>> GetMedicinesAsync();
        Task<MedicineDto> GetMedicineAsync(Guid id);
    }
}
