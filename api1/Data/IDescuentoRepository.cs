using System.Collections.Generic;
using System.Threading.Tasks;

namespace api1.Data
{
    public interface IDescuentoRepository
    {
        Task<IEnumerable<Descuento>> GetAllAsync();
        Task<Descuento?> GetByIdAsync(int id);
        Task<int> CreateAsync(Descuento item);
        Task<int> UpdateAsync(Descuento item);
        Task<int> DeleteAsync(int id);
    }
}
