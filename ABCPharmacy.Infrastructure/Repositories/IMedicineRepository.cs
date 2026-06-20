using ABCPharmacy.Domain.Models;

namespace ABCPharmacy.Infrastructure.Repositories
{
    public interface IMedicineRepository
    {
        Task<List<Medicine>> GetAllAsync();
        Task<Medicine?> GetByIdAsync(Guid id);
    }
}
