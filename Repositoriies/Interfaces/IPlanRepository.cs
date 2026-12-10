using MVC___Session_1.Entities;

namespace MVC___Session_1.Repositoriies.Interfaces
{
    public interface IPlanRepository
    {
        // Get All Plans 
        Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct=default);

        // Get plan by Id
        Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct=default);

        //UPDATE Plan
        Task<int> UpdateAsync(CancellationToken ct=default);
        
    }
}
