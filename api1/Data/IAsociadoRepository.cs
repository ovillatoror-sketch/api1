using System.Collections.Generic;
using System.Threading.Tasks;

namespace api1.Data
{
    public interface IAsociadoRepository
    {
        Task<IEnumerable<Asociado>> GetAllAsync();
        Task<Asociado?> GetByIdAsync(int id);
        Task<int> CreateAsync(Asociado item);
        Task<int> UpdateAsync(Asociado item);
        Task<int> DeleteAsync(int id);
    }
}
