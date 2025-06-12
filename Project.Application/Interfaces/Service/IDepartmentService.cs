namespace Project.Application.Interfaces.Service
{
    public interface IDepartmentService
    {
        Task<bool> IsDepartmentExistAsync(string Id);
    }
}
