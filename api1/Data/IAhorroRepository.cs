using System.Collections.Generic;
using System.Threading.Tasks;

namespace api1.Data
{
    public interface IAhorroRepository
    {
        Task<IEnumerable<Ahorro>> GetAllAsync();
        Task<Ahorro?> GetByIdAsync(int id);
        Task<int> CreateAsync(Ahorro item);
        Task<int> UpdateAsync(Ahorro item);
        Task<int> DeleteAsync(int id);
    }
}
