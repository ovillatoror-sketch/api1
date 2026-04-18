using System.Collections.Generic;
using System.Threading.Tasks;

namespace api1.Data
{
    public interface IPlanillaRepository
    {
        Task<IEnumerable<Planilla>> GetAllAsync();
        Task<Planilla?> GetByIdAsync(int id);
        Task<int> CreateAsync(Planilla item);
        Task<int> CrearPlanillaSPAsync(System.DateTime fecha);
        Task<int> UpdateAsync(Planilla item);
        Task<int> DeleteAsync(int id);
    }
}
