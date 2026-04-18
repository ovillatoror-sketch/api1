using System.Collections.Generic;
using System.Threading.Tasks;

namespace api1.Data
{
    public interface IAbonoRepository
    {
        Task<IEnumerable<Abono>> GetAllAsync();
        Task<Abono?> GetByIdAsync(int id);
        Task<int> CreateAsync(Abono item);
        Task<int> UpdateAsync(Abono item);
        Task<int> DeleteAsync(int id);
    }
}
