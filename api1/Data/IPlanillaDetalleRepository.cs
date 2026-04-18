using System.Collections.Generic;
using System.Threading.Tasks;

namespace api1.Data
{
    public interface IPlanillaDetalleRepository
    {
        Task<IEnumerable<PlanillaDetalle>> GetAllAsync();
        Task<PlanillaDetalle?> GetByIdAsync(int id);
        Task<int> CreateAsync(PlanillaDetalle item);
        Task<int> UpdateAsync(PlanillaDetalle item);
        Task<int> DeleteAsync(int id);
    }
}
