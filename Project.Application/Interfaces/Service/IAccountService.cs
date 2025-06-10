namespace Project.Application.Interfaces.Service
{
    public interface IAccountService
    {
        Task<bool> IsAccountExistAsync(string accountId);
    }
}
