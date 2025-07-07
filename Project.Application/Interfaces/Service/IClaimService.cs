namespace Project.Application.Interfaces.Service
{
    public interface IClaimService
    {
        Task<List<string>> GetUserClaims();
    }
}
