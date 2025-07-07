using Shared.Contracts;

namespace Project.Application.Interfaces.Service
{
    public interface IDepartmentService
    {
        Task<bool> IsDepartmentExistAsync(string Id);
        Task<List<DepartmentDTO>> GetAllDepartmentsAsync();
    }
}
