namespace Project.Application.Interfaces.Service
{
    public interface IUserInfoService
    {
        Task<bool> IsUserInfoExistAsync(string accountId);
    }
}
