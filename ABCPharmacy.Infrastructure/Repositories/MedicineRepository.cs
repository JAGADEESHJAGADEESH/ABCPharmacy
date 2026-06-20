using ABCPharmacy.Domain.Models;
using System.Text.Json;

namespace ABCPharmacy.Infrastructure.Repositories
{
    public class MedicineRepository : IMedicineRepository
    {
        private readonly string _dataFilePath;
        private readonly SemaphoreSlim _fileLock = new(1, 1);

        public MedicineRepository()
        {
            _dataFilePath = Path.Combine("Data", "medicines.json");
        }

        public async Task<Medicine?> GetByIdAsync(Guid id)
        {
            if (id == Guid.Empty) throw new ArgumentException(nameof(id));
            var list = await GetAllAsync().ConfigureAwait(false);
            return list.FirstOrDefault(m => m.Id == id);
        }

       
        public async Task<List<Medicine>> GetAllAsync()
        {
            await _fileLock.WaitAsync().ConfigureAwait(false);
            try
            {
                return await LoadAllInternalAsync().ConfigureAwait(false);
            }
            finally
            {
                _fileLock.Release();
            }
        }

        private async Task<List<Medicine>> LoadAllInternalAsync()
        {
            using var stream = new FileStream(_dataFilePath, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, FileOptions.Asynchronous);
            try
            {
                JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    WriteIndented = true
                };
                var list = await JsonSerializer.DeserializeAsync<List<Medicine>>(stream, _jsonOptions).ConfigureAwait(false);
                return list ?? new List<Medicine>();
            }
            catch (JsonException)
            {
                // If file is corrupted, return empty list rather than throwing to avoid crashing callers unexpectedly.
                return new List<Medicine>();
            }
        }
       
    }
}
